using Microsoft.Extensions.Hosting;

namespace CryptoTaxHelper.Infrastructure.Reports;

public class ReportRetentionService(InMemoryReportStore store, ReportRetentionOptions options) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(options.SweepInterval);
        try
        {
            while (await timer.WaitForNextTickAsync(stoppingToken))
                store.RemoveExpired();
        }
        catch (OperationCanceledException) { }
    }
}
