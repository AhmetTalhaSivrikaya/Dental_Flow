using Dental_Flow.API.Modules.HakedisAnalytics.Services;
using Microsoft.AspNetCore.Mvc;

namespace Dental_Flow.API.Modules.HakedisAnalytics.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HakedisController : ControllerBase
{
    private readonly IHakedisService _hakedisService;
    private readonly IReportExportService _exportService;

    public HakedisController(IHakedisService hakedisService, IReportExportService exportService)
    {
        _hakedisService = hakedisService;
        _exportService = exportService;
    }

    // 1. Alt iþ emri için hakediþ veya 0 TL revizyon hesapla
    [HttpPost("process/{subCaseId}")]
    public async Task<IActionResult> ProcessHakedis(int subCaseId)
    {
        var result = await _hakedisService.ProcessSubCaseHakedisAsync(subCaseId);
        if (!result.Success)
            return BadRequest(result);

        return Ok(result);
    }

    // 2. Aylýk hakediþ özetini getir (Hekim bazlý filtre opsiyonel)
    [HttpGet("monthly-summary")]
    public async Task<IActionResult> GetMonthlySummary([FromQuery] int year, [FromQuery] int month, [FromQuery] int? doctorId = null)
    {
        var summary = await _hakedisService.GetMonthlySummaryAsync(year, month, doctorId);
        return Ok(summary);
    }

    // 3. Dýþ Laboratuvar Performans Karnesini getir
    [HttpGet("lab-performance")]
    public async Task<IActionResult> GetLabPerformance()
    {
        var cards = await _hakedisService.GetLabPerformanceCardsAsync();
        return Ok(cards);
    }

    // 4. Aylýk Hakediþ Raporunu Excel (.xlsx) olarak indir
    [HttpGet("export/excel")]
    public async Task<IActionResult> ExportExcel([FromQuery] int year, [FromQuery] int month, [FromQuery] int? doctorId = null)
    {
        var summary = await _hakedisService.GetMonthlySummaryAsync(year, month, doctorId);
        var fileBytes = _exportService.GenerateExcelReport(summary);
        return File(fileBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", $"Hakedis_{year}_{month:D2}.xlsx");
    }

    // 5. Aylýk Hakediþ Raporunu PDF (.pdf) olarak indir
    [HttpGet("export/pdf")]
    public async Task<IActionResult> ExportPdf([FromQuery] int year, [FromQuery] int month, [FromQuery] int? doctorId = null)
    {
        var summary = await _hakedisService.GetMonthlySummaryAsync(year, month, doctorId);
        var fileBytes = _exportService.GeneratePdfReport(summary);
        return File(fileBytes, "application/pdf", $"Hakedis_{year}_{month:D2}.pdf");
    }
}