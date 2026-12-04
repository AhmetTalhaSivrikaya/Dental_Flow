using Dental_Flow.API.Domain.Entities;
using Dental_Flow.API.Domain.Enums;

namespace Dental_Flow.API.Data;

public static class DbSeeder
{
    public static void Seed(DentalFlowDbContext context)
    {
        if (context.Users.Any()) return;

        // 1. Hekimler (Rapordaki gerçek isimler)
        context.Users.AddRange(
            new User { Id = 1, FullName = "Dr. Mehmet Burak Oran", Role = UserRoleEnum.Doctor, ColorCode = "#2563EB" },
            new User { Id = 2, FullName = "Dr. Hilal Yenilmez", Role = UserRoleEnum.Doctor, ColorCode = "#DB2777" }
        );

        // 2. Laboratuvarlar (Hibrit Yapý)
        context.Labs.AddRange(
            new Lab { Id = 1, Name = "Klinik Ýçi Lab (In-House)", IsInHouse = true, ExpectedDeliveryHours = 24 },
            new Lab { Id = 2, Name = "Anadolu Dental Dýþ Lab", IsInHouse = false, ExpectedDeliveryHours = 72 },
            new Lab { Id = 3, Name = "ProEstetik Dýþ Lab", IsInHouse = false, ExpectedDeliveryHours = 48 }
        );

        // 3. Birim Fiyat Listesi (E-Max bilerek eklenmedi -> Eksik fiyat uyarýsýný test etmek için)
        context.MaterialPrices.AddRange(
            new MaterialPrice { Id = 1, MaterialType = "Zirkonyum", LabId = null, UnitPrice = 1200m },
            new MaterialPrice { Id = 2, MaterialType = "PMMA", LabId = 1, UnitPrice = 300m }
        );

        // 4. Fiziksel Kutular
        context.Boxes.AddRange(
            new Box { Id = 1, BoxNumber = "#01", CurrentLocation = "Klinik" },
            new Box { Id = 2, BoxNumber = "#04", CurrentLocation = "Klinik" },
            new Box { Id = 3, BoxNumber = "#07", CurrentLocation = "Klinik" }
        );

        var now = DateTime.UtcNow;

        // 5. Test Alt Ýþ Emirleri (SubCases)
        context.SubCases.AddRange(
            // Senaryo 1: Normal tamamlanmýþ Zirkonyum iþi (3 diþ x 1200 TL = 3600 TL çýkmalý, 50 saatte zamanýnda teslim)
            new SubCase
            {
                Id = 1,
                BoxId = 1,
                DoctorId = 1,
                LabId = 2,
                ToothNumbers = "11,21,22",
                ToothCount = 3,
                MaterialType = "Zirkonyum",
                VitaShade = "A2",
                Status = SubCaseStatusEnum.Tamamlandi,
                IsRevision = false,
                SentToLabAt = now.AddHours(-60),
                ReturnedToClinicAt = now.AddHours(-10),
                CompletedAt = now
            },
            // Senaryo 2: Provadan Ýade / Revizyon iþi (0 TL çýkmalý ve ProEstetik Lab hata sayacý +1 artmalý)
            new SubCase
            {
                Id = 2,
                BoxId = 2,
                DoctorId = 2,
                LabId = 3,
                ToothNumbers = "36,37",
                ToothCount = 2,
                MaterialType = "Zirkonyum",
                VitaShade = "A3",
                Status = SubCaseStatusEnum.RevizyonIade,
                IsRevision = true,
                SentToLabAt = now.AddHours(-70),
                ReturnedToClinicAt = now.AddHours(-5),
                CompletedAt = now
            },
            // Senaryo 3: Birim fiyatý tanýmlanmamýþ malzeme (Uyarý vermeli ve hesaplamayý bekletmeli)
            new SubCase
            {
                Id = 3,
                BoxId = 3,
                DoctorId = 1,
                LabId = 2,
                ToothNumbers = "14",
                ToothCount = 1,
                MaterialType = "E-Max",
                VitaShade = "B1",
                Status = SubCaseStatusEnum.Tamamlandi,
                IsRevision = false,
                SentToLabAt = now.AddHours(-40),
                ReturnedToClinicAt = now.AddHours(-2),
                CompletedAt = now
            }
        );

        context.SaveChanges();
    }
}