using Dental_Flow.API.Data;
using Dental_Flow.API.Domain.Entities;
using Dental_Flow.API.Modules.HakedisAnalytics.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Dental_Flow.API.Modules.HakedisAnalytics.Services;

public class HakedisService : IHakedisService
{
    private readonly DentalFlowDbContext _context;

    public HakedisService(DentalFlowDbContext context)
    {
        _context = context;
    }

    public async Task<HakedisCalculationResultDto> ProcessSubCaseHakedisAsync(int subCaseId)
    {
        var subCase = await _context.SubCases.FirstOrDefaultAsync(s => s.Id == subCaseId);
        if (subCase == null)
            return new HakedisCalculationResultDto { Success = false, Message = "Alt iþ emri bulunamadý." };

        var lab = await _context.Labs.FirstOrDefaultAsync(l => l.Id == subCase.LabId);
        if (lab == null)
            return new HakedisCalculationResultDto { Success = false, Message = "Ýlgili laboratuvar kaydý bulunamadý." };

        // FR-09: Revizyon 0 TL Ýstisna Kuralý
        if (subCase.IsRevision)
        {
            lab.RevisionErrorCount += 1;

            var revisionRecord = new HakedisRecord
            {
                SubCaseId = subCase.Id,
                DoctorId = subCase.DoctorId,
                LabId = subCase.LabId,
                MaterialType = subCase.MaterialType,
                ToothCount = subCase.ToothCount,
                UnitPrice = 0m,
                TotalAmount = 0m,
                IsRevision = true,
                ProcessedAt = DateTime.UtcNow
            };

            _context.HakedisRecords.Add(revisionRecord);
            await _context.SaveChangesAsync();

            return new HakedisCalculationResultDto
            {
                Success = true,
                Message = $"Revizyon kuralý uygulandý: Hakediþ 0 TL kaydedildi ve {lab.Name} hata sayacý artýrýldý.",
                HakedisRecordId = revisionRecord.Id,
                CalculatedAmount = 0m,
                IsRevisionZeroRuleApplied = true
            };
        }

        // UC-04 Ýstisna Durumu: Önce laboratuvara özel fiyat, yoksa genel tarife aranýr
        var priceEntry = await _context.MaterialPrices
            .FirstOrDefaultAsync(p => p.MaterialType == subCase.MaterialType && p.LabId == subCase.LabId)
            ?? await _context.MaterialPrices
            .FirstOrDefaultAsync(p => p.MaterialType == subCase.MaterialType && p.LabId == null);

        if (priceEntry == null)
        {
            return new HakedisCalculationResultDto
            {
                Success = false,
                Message = $"UYARI: '{subCase.MaterialType}' malzemesi için birim fiyat tanýmlý deðil. Hesaplama bekletildi."
            };
        }

        // FR-08: Malzeme Birim Fiyatý x Diþ Adedi
        decimal totalAmount = priceEntry.UnitPrice * subCase.ToothCount;

        var record = new HakedisRecord
        {
            SubCaseId = subCase.Id,
            DoctorId = subCase.DoctorId,
            LabId = subCase.LabId,
            MaterialType = subCase.MaterialType,
            ToothCount = subCase.ToothCount,
            UnitPrice = priceEntry.UnitPrice,
            TotalAmount = totalAmount,
            IsRevision = false,
            ProcessedAt = DateTime.UtcNow
        };

        _context.HakedisRecords.Add(record);
        await _context.SaveChangesAsync();

        return new HakedisCalculationResultDto
        {
            Success = true,
            Message = "Hakediþ baþarýyla hesaplandý ve aylýk döküme iþlendi.",
            HakedisRecordId = record.Id,
            CalculatedAmount = totalAmount,
            IsRevisionZeroRuleApplied = false
        };
    }

    public async Task<MonthlyHakedisSummaryDto> GetMonthlySummaryAsync(int year, int month, int? doctorId = null)
    {
        var query = _context.HakedisRecords
            .Where(r => r.ProcessedAt.Year == year && r.ProcessedAt.Month == month);

        if (doctorId.HasValue)
            query = query.Where(r => r.DoctorId == doctorId.Value);

        var records = await query.ToListAsync();
        var users = await _context.Users.ToDictionaryAsync(u => u.Id, u => u.FullName);
        var labs = await _context.Labs.ToDictionaryAsync(l => l.Id, l => l.Name);
        var subCases = await _context.SubCases.ToDictionaryAsync(s => s.Id, s => s.BoxId);
        var boxes = await _context.Boxes.ToDictionaryAsync(b => b.Id, b => b.BoxNumber);

        var items = records.Select(r =>
        {
            var boxId = subCases.GetValueOrDefault(r.SubCaseId);
            var boxNum = boxes.GetValueOrDefault(boxId, "-");

            return new HakedisLineItemDto
            {
                SubCaseId = r.SubCaseId,
                BoxNumber = boxNum,
                DoctorName = users.GetValueOrDefault(r.DoctorId, "Bilinmeyen Hekim"),
                LabName = labs.GetValueOrDefault(r.LabId, "Bilinmeyen Lab"),
                MaterialType = r.MaterialType,
                ToothCount = r.ToothCount,
                UnitPrice = r.UnitPrice,
                TotalAmount = r.TotalAmount,
                IsRevision = r.IsRevision,
                ProcessedAt = r.ProcessedAt
            };
        }).ToList();

        return new MonthlyHakedisSummaryDto
        {
            Year = year,
            Month = month,
            DoctorId = doctorId,
            DoctorName = doctorId.HasValue && users.ContainsKey(doctorId.Value)
                ? users[doctorId.Value]
                : "Tüm Hekimler (Konsolide)",
            TotalPayableAmount = items.Where(i => !i.IsRevision).Sum(i => i.TotalAmount),
            TotalCompletedCases = items.Count(i => !i.IsRevision),
            TotalZeroTlRevisionCases = items.Count(i => i.IsRevision),
            Items = items
        };
    }

    public async Task<List<LabPerformanceCardDto>> GetLabPerformanceCardsAsync()
    {
        var externalLabs = await _context.Labs.Where(l => !l.IsInHouse).ToListAsync();
        var allSubCases = await _context.SubCases.ToListAsync();
        var cards = new List<LabPerformanceCardDto>();

        foreach (var lab in externalLabs)
        {
            var labCases = allSubCases.Where(s => s.LabId == lab.Id).ToList();
            var deliveredCases = labCases
                .Where(s => s.SentToLabAt.HasValue && s.ReturnedToClinicAt.HasValue)
                .ToList();

            double avgHours = deliveredCases.Any()
                ? deliveredCases.Average(s => (s.ReturnedToClinicAt!.Value - s.SentToLabAt!.Value).TotalHours)
                : 0;

            int onTimeCount = deliveredCases
                .Count(s => (s.ReturnedToClinicAt!.Value - s.SentToLabAt!.Value).TotalHours <= lab.ExpectedDeliveryHours);

            double onTimeRate = deliveredCases.Any()
                ? Math.Round((double)onTimeCount / deliveredCases.Count * 100, 1)
                : 100.0;

            double revisionRate = labCases.Any()
                ? Math.Round((double)lab.RevisionErrorCount / labCases.Count * 100, 1)
                : 0.0;

            cards.Add(new LabPerformanceCardDto
            {
                LabId = lab.Id,
                LabName = lab.Name,
                TotalCases = labCases.Count,
                AverageDeliveryHours = Math.Round(avgHours, 1),
                OnTimeDeliveryRate = onTimeRate,
                RevisionErrorRate = revisionRate,
                RevisionErrorCount = lab.RevisionErrorCount
            });
        }

        // En yüksek zamanýnda teslimat ve en düþük hata oranýna göre sýrala
        return cards
            .OrderByDescending(c => c.OnTimeDeliveryRate)
            .ThenBy(c => c.RevisionErrorRate)
            .ToList();
    }
}