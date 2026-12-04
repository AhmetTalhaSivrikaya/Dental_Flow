using Dental_Flow.API.Modules.HakedisAnalytics.DTOs;

namespace Dental_Flow.API.Modules.HakedisAnalytics.Services;

public interface IHakedisService
{
    // FR-08 & FR-09: Alt iþ emri tamamlandýðýnda veya revizyon iþaretlendiðinde hakediþ iþler
    Task<HakedisCalculationResultDto> ProcessSubCaseHakedisAsync(int subCaseId);

    // Aylýk konsolide veya hekim bazlý hakediþ dökümü getirir
    Task<MonthlyHakedisSummaryDto> GetMonthlySummaryAsync(int year, int month, int? doctorId = null);

    // FR-10: Dýþ laboratuvarlarýn performans karnesini ve sýralamasýný hesaplar
    Task<List<LabPerformanceCardDto>> GetLabPerformanceCardsAsync();
}