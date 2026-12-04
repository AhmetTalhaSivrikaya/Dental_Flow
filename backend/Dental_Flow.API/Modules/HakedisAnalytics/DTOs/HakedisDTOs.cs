namespace Dental_Flow.API.Modules.HakedisAnalytics.DTOs;

public class HakedisCalculationResultDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public int? HakedisRecordId { get; set; }
    public decimal CalculatedAmount { get; set; }
    public bool IsRevisionZeroRuleApplied { get; set; }
}

public class MonthlyHakedisSummaryDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int? DoctorId { get; set; }
    public string DoctorName { get; set; } = "Tüm Hekimler (Konsolide)";
    public decimal TotalPayableAmount { get; set; }
    public int TotalCompletedCases { get; set; }
    public int TotalZeroTlRevisionCases { get; set; }
    public List<HakedisLineItemDto> Items { get; set; } = new();
}

public class HakedisLineItemDto
{
    public int SubCaseId { get; set; }
    public string BoxNumber { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string LabName { get; set; } = string.Empty;
    public string MaterialType { get; set; } = string.Empty;
    public int ToothCount { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsRevision { get; set; }
    public DateTime ProcessedAt { get; set; }
}

public class LabPerformanceCardDto
{
    public int LabId { get; set; }
    public string LabName { get; set; } = string.Empty;
    public int TotalCases { get; set; }
    public double AverageDeliveryHours { get; set; }
    public double OnTimeDeliveryRate { get; set; } // Yüzde (%)
    public double RevisionErrorRate { get; set; }  // Yüzde (%)
    public int RevisionErrorCount { get; set; }
}