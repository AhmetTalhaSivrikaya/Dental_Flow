namespace Dental_Flow.API.Domain.Entities;

public class HakedisRecord
{
    public int Id { get; set; }
    public int SubCaseId { get; set; }
    public int DoctorId { get; set; }
    public int LabId { get; set; }
    public string MaterialType { get; set; } = string.Empty;
    public int ToothCount { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; } // Normalde UnitPrice * ToothCount, Revizyonda 0 TL
    public bool IsRevision { get; set; }
    public DateTime ProcessedAt { get; set; } = DateTime.UtcNow;
}
