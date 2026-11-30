using Xunit;
using QuestPDF.Infrastructure;
using CryptoTaxHelper.Application.Models;
using CryptoTaxHelper.Application.Services;
using CryptoTaxHelper.Infrastructure.Reports;
using FluentAssertions;
using System.IO.Compression;
using UglyToad.PdfPig;

namespace CryptoTaxHelper.Application.Tests;

public class YearFilterTests
{
    private static ProcessedTransaction Tx(int y, int m, decimal amt) => new()
    {
        Time = new DateTime(y, m, 15, 10, 30, 45, DateTimeKind.Utc),
        CryptoAmount = amt,
        EurAmount = amt * 100m,
        FromCurrency = "EUR",
        ToCurrency = "BTC",
        Type = TransactionType.Buy,
        Rate = 100m,
        Fee = 0m,
        FeeCurrency = "EUR",
        Source = "test"
    };

    private static TaxReport Report() => new()
    {
        Currencies = new Dictionary<string, CurrencyReport>
        {
            ["BTC"] = new CurrencyReport
            {
                Years = new Dictionary<string, YearSummary>
                {
                    ["2022"] = new YearSummary { Period = "1.1.2022-31.12.2022" },
                    ["2023"] = new YearSummary { Period = "1.1.2023-31.12.2023" }
                },
                Transactions = new List<ProcessedTransaction> { Tx(2022, 3, 1m), Tx(2022, 5, 2m), Tx(2023, 7, 3m) }
            }
        }
    };

    [Fact]
    public void FilterByYear_KeepsOnlyTransactionsOfSelectedYear()
    {
        var filtered = ReportService.FilterByYear(Report(), 2023);
        filtered.Currencies["BTC"].Transactions.Should().ContainSingle()
            .Which.Time.Year.Should().Be(2023);
    }

    [Fact]
    public async Task Pdf_ForFilteredYear_ListsNoOtherYearTransactions()
    {
        var filtered = ReportService.FilterByYear(Report(), 2023);
        QuestPDF.Settings.License = LicenseType.Community;
        var zip = await new PdfReportGenerator().GeneratePdfZipAsync(filtered);

        using var archive = new ZipArchive(new MemoryStream(zip));
        var entry = archive.Entries.Single();
        using var ms = new MemoryStream();
        using (var es = entry.Open()) es.CopyTo(ms);
        using var pdf = PdfDocument.Open(ms.ToArray());
        var text = string.Join("\n", pdf.GetPages().Select(p => p.Text));

        text.Should().Contain("15.07.2023");
        text.Should().NotContain("15.03.2022");
        text.Should().NotContain("15.05.2022");
    }
}
