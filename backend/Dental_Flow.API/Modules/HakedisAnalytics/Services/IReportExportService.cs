using Dental_Flow.API.Modules.HakedisAnalytics.DTOs;

namespace Dental_Flow.API.Modules.HakedisAnalytics.Services;

public interface IReportExportService
{
    byte[] GenerateExcelReport(MonthlyHakedisSummaryDto summary);
    byte[] GeneratePdfReport(MonthlyHakedisSummaryDto summary);
}