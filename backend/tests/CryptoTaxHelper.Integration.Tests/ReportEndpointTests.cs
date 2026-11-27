using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Xunit;

namespace CryptoTaxHelper.Integration.Tests;

public class ReportEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ReportEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    private const string SampleCsv = """
        time,type,fromCurrency,toCurrency,eurAmount,cryptoAmount,rate,fee,feeCurrency
        2024-01-01T10:00:00+02:00,buy,EUR,BTC,10000,1.0,10000,0,EUR
        2024-02-01T10:00:00+02:00,sell,BTC,EUR,15000,1.0,15000,0,EUR
        """;

    [Fact]
    public async Task Generate_ValidCsv_ReturnsReportIdAndMetrics()
    {
        var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(Encoding.UTF8.GetBytes(SampleCsv));
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("text/csv");
        content.Add(fileContent, "file", "test.csv");

        var response = await _client.PostAsync("/report/generate", content);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var json = await response.Content.ReadAsStringAsync();
        var doc = JsonDocument.Parse(json);
        doc.RootElement.GetProperty("report_id").GetString().Should().NotBeNullOrEmpty();
        doc.RootElement.GetProperty("pricing_metrics").GetProperty("total_sales_transactions").GetInt32().Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Generate_NonCsvFile_Returns400()
    {
        var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(Encoding.UTF8.GetBytes("not a csv"));
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("text/plain");
        content.Add(fileContent, "file", "test.txt");

        var response = await _client.PostAsync("/report/generate", content);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Download_ValidReportId_ReturnsZip()
    {
        // First generate
        var genContent = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(Encoding.UTF8.GetBytes(SampleCsv));
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("text/csv");
        genContent.Add(fileContent, "file", "test.csv");

        var genResponse = await _client.PostAsync("/report/generate", genContent);
        var genJson = await genResponse.Content.ReadAsStringAsync();
        var reportId = JsonDocument.Parse(genJson).RootElement.GetProperty("report_id").GetString();

        // Then download
        var dlResponse = await _client.GetAsync($"/report/download/{reportId}");

        dlResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        dlResponse.Content.Headers.ContentType!.MediaType.Should().Be("application/zip");
    }

    [Fact]
    public async Task Download_InvalidReportId_Returns404()
    {
        var response = await _client.GetAsync("/report/download/nonexistent-id");

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Generate_WithYearFilter_FiltersCorrectly()
    {
        var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(Encoding.UTF8.GetBytes(SampleCsv));
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("text/csv");
        content.Add(fileContent, "file", "test.csv");

        var response = await _client.PostAsync("/report/generate?year=2024", content);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Generate_WithNonMatchingYear_Returns400()
    {
        var content = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(Encoding.UTF8.GetBytes(SampleCsv));
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("text/csv");
        content.Add(fileContent, "file", "test.csv");

        var response = await _client.PostAsync("/report/generate?year=2020", content);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Generate_MalformedCsv_ReturnsStableCodeAndLeaksNothing()
    {
        var logs = new List<string>();
        var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
            b.ConfigureLogging(l => l.AddProvider(new CapturingProvider(logs))));
        var client = factory.CreateClient();
        const string secret = "SECRET_CSV_VALUE_123";
        var csv = "time,type,fromCurrency,toCurrency,eurAmount,cryptoAmount,rate,fee,feeCurrency\n"
                  + $"2024-01-01T10:00:00+02:00,buy,EUR,BTC,{secret},1.0,10000,0,EUR\n";
        var content = new MultipartFormDataContent();
        content.Add(new ByteArrayContent(Encoding.UTF8.GetBytes(csv)), "file", "bad.csv");

        var response = await client.PostAsync("/report/generate", content);
        var body = await response.Content.ReadAsStringAsync();

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        JsonDocument.Parse(body).RootElement.GetProperty("code").GetString().Should().Be("malformed_csv");
        body.Should().NotContain(secret).And.NotContain("input string");
        logs.Should().NotBeEmpty();
        logs.Should().NotContain(l => l.Contains(secret));
    }

    private sealed class CapturingProvider(List<string> sink) : ILoggerProvider
    {
        public ILogger CreateLogger(string categoryName) => new Capture(sink);
        public void Dispose() { }
        private sealed class Capture(List<string> sink) : ILogger
        {
            public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
            public bool IsEnabled(LogLevel logLevel) => true;
            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
            {
                lock (sink) sink.Add(formatter(state, exception) + (exception?.ToString() ?? ""));
            }
        }
    }
}
