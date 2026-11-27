using CryptoTaxHelper.Application.Interfaces;
using CryptoTaxHelper.Infrastructure.Brokers.Coinmotion;
using CryptoTaxHelper.Infrastructure.Reports;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace CryptoTaxHelper.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, ReportRetentionOptions? retention = null)
    {
        services.AddSingleton<IBrokerFileParser, CoinmotionCsvParser>();
        services.AddSingleton<IReportGenerator, PdfReportGenerator>();
        services.TryAddSingleton(TimeProvider.System);
        services.AddSingleton(retention ?? new ReportRetentionOptions());
        services.AddSingleton(sp => new InMemoryReportStore(
            sp.GetRequiredService<ReportRetentionOptions>(), sp.GetRequiredService<TimeProvider>()));
        services.AddSingleton<IReportStore>(sp => sp.GetRequiredService<InMemoryReportStore>());
        services.AddHostedService<ReportRetentionService>();
        return services;
    }
}
