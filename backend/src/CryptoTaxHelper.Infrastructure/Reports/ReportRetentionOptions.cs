namespace CryptoTaxHelper.Infrastructure.Reports;

public class ReportRetentionOptions
{
    public TimeSpan Ttl { get; set; } = TimeSpan.FromMinutes(30);
    public TimeSpan SweepInterval { get; set; } = TimeSpan.FromMinutes(1);
}
