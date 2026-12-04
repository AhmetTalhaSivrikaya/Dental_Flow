using Dental_Flow.API.Domain.Enums;

namespace Dental_Flow.API.Domain.Entities;

public class SubCase
{
    public int Id { get; set; }
    public int BoxId { get; set; }
    public int DoctorId { get; set; }
    public int LabId { get; set; }

    public string ToothNumbers { get; set; } = string.Empty; // Örn: "11,21,22" (FDI)
    public int ToothCount { get; set; } // Hakediþ çarpaný (Diþ adedi)
    public string MaterialType { get; set; } = string.Empty; // Örn: "Zirkonyum", "E-Max", "PMMA"
    public string VitaShade { get; set; } = string.Empty; // Örn: "A1", "A2"

    public SubCaseStatusEnum Status { get; set; } = SubCaseStatusEnum.KlinikteOnayli;
    public bool IsRevision { get; set; } = false; // True ise hakediþ 0 TL

    // Performans karnesi (FR-10) zaman damgalarý
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SentToLabAt { get; set; }
    public DateTime? ReturnedToClinicAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}