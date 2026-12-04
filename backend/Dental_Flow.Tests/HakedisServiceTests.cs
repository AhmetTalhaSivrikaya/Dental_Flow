using Dental_Flow.API.Data;
using Dental_Flow.API.Domain.Entities;
using Dental_Flow.API.Domain.Enums;
using Dental_Flow.API.Modules.HakedisAnalytics.Services;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Dental_Flow.Tests;

public class HakedisServiceTests
{
    // Her test için birbirinden bağımsız temiz bir InMemory veritabanı oluşturur
    private DentalFlowDbContext CreateFreshContext()
    {
        var options = new DbContextOptionsBuilder<DentalFlowDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        return new DentalFlowDbContext(options);
    }

    [Fact]
    public async Task ProcessSubCaseHakedis_NormalVaka_BirimFiyatVeDisAdediCarpilmali()
    {
        // Arrange (Hazırlık)
        using var context = CreateFreshContext();
        context.Labs.Add(new Lab { Id = 1, Name = "Anadolu Dental", IsInHouse = false });
        context.MaterialPrices.Add(new MaterialPrice { Id = 1, MaterialType = "Zirkonyum", UnitPrice = 1200m });
        context.SubCases.Add(new SubCase
        {
            Id = 10,
            DoctorId = 1,
            LabId = 1,
            MaterialType = "Zirkonyum",
            ToothCount = 3,
            IsRevision = false,
            Status = SubCaseStatusEnum.Tamamlandi
        });
        await context.SaveChangesAsync();

        var service = new HakedisService(context);

        // Act (Eylem)
        var result = await service.ProcessSubCaseHakedisAsync(10);

        // Assert (Doğrulama)
        Assert.True(result.Success);
        Assert.Equal(3600m, result.CalculatedAmount);
        Assert.False(result.IsRevisionZeroRuleApplied);
    }

    [Fact]
    public async Task ProcessSubCaseHakedis_RevizyonVakasi_SifirTlYazilmaliVeLabHataSayaciArtmali()
    {
        // Arrange (FR-09 Doğrulaması)
        using var context = CreateFreshContext();
        context.Labs.Add(new Lab { Id = 2, Name = "ProEstetik Lab", IsInHouse = false, RevisionErrorCount = 0 });
        context.MaterialPrices.Add(new MaterialPrice { Id = 1, MaterialType = "Zirkonyum", UnitPrice = 1200m });
        context.SubCases.Add(new SubCase
        {
            Id = 20,
            DoctorId = 2,
            LabId = 2,
            MaterialType = "Zirkonyum",
            ToothCount = 4,
            IsRevision = true, // Provadan iade / revizyon
            Status = SubCaseStatusEnum.RevizyonIade
        });
        await context.SaveChangesAsync();

        var service = new HakedisService(context);

        // Act
        var result = await service.ProcessSubCaseHakedisAsync(20);
        var updatedLab = await context.Labs.FindAsync(2);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(0m, result.CalculatedAmount);
        Assert.True(result.IsRevisionZeroRuleApplied);
        Assert.Equal(1, updatedLab!.RevisionErrorCount);
    }

    [Fact]
    public async Task ProcessSubCaseHakedis_FiyatiTanimsizMalzeme_UyariVermeliVeKayitOlusturmamali()
    {
        // Arrange (UC-04 İstisna Doğrulaması)
        using var context = CreateFreshContext();
        context.Labs.Add(new Lab { Id = 1, Name = "Anadolu Dental", IsInHouse = false });
        context.SubCases.Add(new SubCase
        {
            Id = 30,
            DoctorId = 1,
            LabId = 1,
            MaterialType = "E-Max", // Fiyat listesinde yok
            ToothCount = 2,
            IsRevision = false
        });
        await context.SaveChangesAsync();

        var service = new HakedisService(context);

        // Act
        var result = await service.ProcessSubCaseHakedisAsync(30);

        // Assert
        Assert.False(result.Success);
        Assert.Contains("birim fiyat tanımlı değil", result.Message);
        Assert.Empty(context.HakedisRecords);
    }

    [Fact]
    public async Task GetLabPerformanceCards_TeslimSuresiVeZamanindaTeslimOraniDogruHesaplanmali()
    {
        // Arrange (FR-10 Performans Karnesi Doğrulaması)
        using var context = CreateFreshContext();
        var now = DateTime.UtcNow;

        context.Labs.Add(new Lab { Id = 1, Name = "Hızlı Lab", IsInHouse = false, ExpectedDeliveryHours = 48, RevisionErrorCount = 0 });
        context.SubCases.AddRange(
            new SubCase { Id = 1, LabId = 1, SentToLabAt = now.AddHours(-30), ReturnedToClinicAt = now }, // 30 saat (Zamanında)
            new SubCase { Id = 2, LabId = 1, SentToLabAt = now.AddHours(-60), ReturnedToClinicAt = now }  // 60 saat (Gecikmeli)
        );
        await context.SaveChangesAsync();

        var service = new HakedisService(context);

        // Act
        var cards = await service.GetLabPerformanceCardsAsync();

        // Assert
        var card = Assert.Single(cards);
        Assert.Equal(45.0, card.AverageDeliveryHours); // (30 + 60) / 2 = 45 saat
        Assert.Equal(50.0, card.OnTimeDeliveryRate);   // 2 işten 1'i zamanında = %50
    }
}