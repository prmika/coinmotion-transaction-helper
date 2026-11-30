namespace CryptoTaxHelper.Domain;

public static class HoldingPeriod
{
    /// <summary>
    /// Long holding = sale instant is at or after the purchase timestamp plus ten calendar years
    /// (DateTimeOffset.AddYears, purchase UTC offset kept). A 29 Feb purchase reaches ten years on 28 Feb.
    /// </summary>
    public static bool IsLongHolding(DateTimeOffset purchaseTime, DateTimeOffset soldTime) =>
        soldTime >= purchaseTime.AddYears(Constants.LongHoldingPeriodYears);
}
