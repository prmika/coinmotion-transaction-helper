using CryptoTaxHelper.Application.Services;

namespace CryptoTaxHelper.Api.Endpoints;

public static class ReportEndpoints
{
    public static void MapReportEndpoints(this WebApplication app)
    {
        app.MapPost("/report/generate", GenerateReport)
            .DisableAntiforgery();

        app.MapGet("/report/download/{reportId}", DownloadReport);
    }

    private static async Task<IResult> GenerateReport(
        IFormFile file,
        int? year,
        ReportService reportService,
        ILogger<ReportService> logger,
        CancellationToken ct)
    {
        if (file is null || !file.FileName.EndsWith(".csv", StringComparison.OrdinalIgnoreCase))
            return Results.BadRequest(new { code = "invalid_file_type", detail = "Upload a .csv file" });

        if (file.Length == 0)
            return Results.BadRequest(new { code = "empty_file", detail = "File is empty" });

        try
        {
            var parser = reportService.GetParser("coinmotion");

            using var stream = file.OpenReadStream();
            var transactions = await parser.ParseAsync(stream, ct);

            if (transactions.Count == 0)
                return Results.BadRequest(new { code = "no_transactions", detail = "No valid transactions found in CSV" });

            var report = ReportService.ProcessTransactions(transactions);

            if (report.InventoryDeficits.Count > 0)
            {
                return Results.UnprocessableEntity(new
                {
                    code = "inventory_reconciliation_failed",
                    status = report.ValidationStatus,
                    detail = "Inventory reconciliation failed. The imported data does not contain enough crypto quantity for one or more sales.",
                    message_fi = "Tietomäärän täsmäytys ei täsmää. Tarkista alkuperäinen Coinmotion-vienti ja muut lompakot tai pörssit. Älä lisää keinotekoista nollariviä.",
                    message_en = "Inventory reconciliation failed. Check the original Coinmotion export and other wallets or exchanges. Do not add an artificial zero-cost row.",
                    deficits = report.InventoryDeficits
                });
            }

            if (year.HasValue)
            {
                report = ReportService.FilterByYear(report, year.Value);
                if (report.Currencies.Count == 0)
                    return Results.BadRequest(new { code = "no_data_for_year", detail = "No report data found for the requested year." });
            }

            var metrics = ReportService.CalculateMetrics(report);
            var reportId = await reportService.GenerateAndStoreReportAsync(report, ct);

            return Results.Ok(new
            {
                report_id = reportId,
                pricing_metrics = new
                {
                    total_sales_transactions = metrics.TotalSalesTransactions,
                    total_sales_volume_eur = metrics.TotalSalesVolumeEur,
                    total_profit_loss_eur = metrics.TotalProfitLossEur
                }
            });
        }
        catch (FormatException)
        {
            // Log operational metadata only: never exception messages or CSV content.
            logger.LogWarning("Report generation rejected: malformed CSV (code={Code}, size={Size})", "malformed_csv", file.Length);
            return Results.BadRequest(new { code = "malformed_csv", detail = "The CSV file could not be parsed. Check the file is an unmodified Coinmotion export." });
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError("Report generation failed (code={Code}, exceptionType={ExceptionType})", "report_generation_failed", ex.GetType().Name);
            return Results.Json(new { code = "report_generation_failed", detail = "Report generation failed." }, statusCode: 500);
        }
    }

    private static IResult DownloadReport(string reportId, ReportService reportService)
    {
        var data = reportService.RetrieveReport(reportId);
        if (data is null)
            return Results.NotFound(new { code = "report_not_found", detail = "Report not found or has expired" });

        reportService.RemoveReport(reportId);

        return Results.File(data, "application/zip", "pdf_reports.zip");
    }
}
