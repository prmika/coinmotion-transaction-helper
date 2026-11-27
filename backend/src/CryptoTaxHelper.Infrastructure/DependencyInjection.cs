using CryptoTaxHelper.Application.Interfaces;
using CryptoTaxHelper.Infrastructure.Brokers.Coinmotion;
using CryptoTaxHelper.Infrastructure.Reports;
using Microsoft.Extensions.DependencyInjection;

namespace CryptoTaxHelper.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IBrokerFileParser, CoinmotionCsvParser>();
        services.AddSingleton<IReportGenerator, PdfReportGenerator>();
        services.AddSingleton(new ReportRetentionOptions());
        services.AddSingleton(sp => new InMemoryReportStore(
            sp.GetRequiredService<ReportRetentionOptions>(), TimeProvider.System));
        services.AddSingleton<IReportStore>(sp => sp.GetRequiredService<InMemoryReportStore>());
        services.AddHostedService<ReportRetentionService>();
        return services;
    }
}
