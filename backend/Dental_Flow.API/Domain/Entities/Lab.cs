namespace Dental_Flow.API.Domain.Entities;

public class Lab
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsInHouse { get; set; } // True: Klinik Ýçi, False: Dýþ Partner Lab
    public int RevisionErrorCount { get; set; } = 0; // FR-09: Revizyon hata sayacý
    public int ExpectedDeliveryHours { get; set; } = 72; // Zamanýnda teslimat hedefi (saat)
}