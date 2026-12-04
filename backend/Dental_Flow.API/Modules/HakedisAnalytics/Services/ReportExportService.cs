using ClosedXML.Excel;
using Dental_Flow.API.Modules.HakedisAnalytics.DTOs;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Dental_Flow.API.Modules.HakedisAnalytics.Services;

public class ReportExportService : IReportExportService
{
    public byte[] GenerateExcelReport(MonthlyHakedisSummaryDto summary)
    {
        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Hakedis_Dokumu");

        // Baþlýk Bilgileri
        worksheet.Cell(1, 1).Value = $"Ordent Diþ Polikliniði - Aylýk Hakediþ Raporu ({summary.Month:D2}/{summary.Year})";
        worksheet.Cell(1, 1).Style.Font.Bold = true;
        worksheet.Cell(1, 1).Style.Font.FontSize = 14;

        worksheet.Cell(2, 1).Value = $"Filtre: {summary.DoctorName}";
        worksheet.Cell(3, 1).Value = $"Toplam Ödenecek Tutar: {summary.TotalPayableAmount:N2} TL | Tamamlanan: {summary.TotalCompletedCases} | Revizyon (0 TL): {summary.TotalZeroTlRevisionCases}";

        // Tablo Baþlýklarý
        string[] headers = { "Kutu No", "Hekim", "Laboratuvar", "Malzeme", "Diþ Adedi", "Birim Fiyat (TL)", "Tutar (TL)", "Durum" };
        for (int i = 0; i < headers.Length; i++)
        {
            var cell = worksheet.Cell(5, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.LightGray;
        }

        // Satýrlar
        int row = 6;
        foreach (var item in summary.Items)
        {
            worksheet.Cell(row, 1).Value = item.BoxNumber;
            worksheet.Cell(row, 2).Value = item.DoctorName;
            worksheet.Cell(row, 3).Value = item.LabName;
            worksheet.Cell(row, 4).Value = item.MaterialType;
            worksheet.Cell(row, 5).Value = item.ToothCount;
            worksheet.Cell(row, 6).Value = item.UnitPrice;
            worksheet.Cell(row, 7).Value = item.TotalAmount;
            worksheet.Cell(row, 8).Value = item.IsRevision ? "REVÝZYON (0 TL)" : "Tamamlandý";

            if (item.IsRevision)
                worksheet.Row(row).Style.Font.FontColor = XLColor.Red;

            row++;
        }

        worksheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public byte[] GeneratePdfReport(MonthlyHakedisSummaryDto summary)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(2, Unit.Centimetre);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(col =>
                {
                    col.Item().Text($"Ordent Diþ Polikliniði - Hakediþ Dökümü ({summary.Month:D2}/{summary.Year})").Bold().FontSize(16);
                    col.Item().Text($"Kapsam: {summary.DoctorName}").FontSize(11);
                    col.Item().PaddingTop(5).Text($"Toplam Hakediþ: {summary.TotalPayableAmount:N2} TL  |  Revizyon (0 TL) Sayýsý: {summary.TotalZeroTlRevisionCases}").Bold();
                });

                page.Content().PaddingVertical(15).Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(50);  // Kutu
                        columns.RelativeColumn(2);   // Hekim
                        columns.RelativeColumn(2);   // Lab
                        columns.RelativeColumn(2);   // Malzeme
                        columns.ConstantColumn(40);  // Adet
                        columns.RelativeColumn(1.5f);// Tutar
                    });

                    table.Header(header =>
                    {
                        header.Cell().Text("Kutu").Bold();
                        header.Cell().Text("Hekim").Bold();
                        header.Cell().Text("Laboratuvar").Bold();
                        header.Cell().Text("Malzeme").Bold();
                        header.Cell().Text("Diþ").Bold();
                        header.Cell().AlignRight().Text("Tutar (TL)").Bold();
                    });

                    foreach (var item in summary.Items)
                    {
                        table.Cell().Text(item.BoxNumber);
                        table.Cell().Text(item.DoctorName);
                        table.Cell().Text(item.LabName);
                        table.Cell().Text(item.IsRevision ? $"{item.MaterialType} (REVÝZYON)" : item.MaterialType);
                        table.Cell().Text(item.ToothCount.ToString());
                        table.Cell().AlignRight().Text($"{item.TotalAmount:N2}");
                    }
                });

                page.Footer().AlignCenter().Text(x =>
                {
                    x.Span("DentalFlow Yönetim Sistemi - Sayfa ");
                    x.CurrentPageNumber();
                });
            });
        });

        return document.GeneratePdf();
    }
}