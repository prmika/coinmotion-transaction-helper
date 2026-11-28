# Cost calculation contract

The report service uses FIFO lots for each cryptocurrency.

- **Fees are stated separately (owner decision, issue #54).** Purchase fees are NOT added to acquisition cost, and sale fees are NOT deducted from sale proceeds or profit/loss. The user enters buy and sell fees separately in OmaVero (which has separate boxes for them).
- The PDF report states EUR buy fees and EUR sell fees per year (`YearSummary.TotalBuyFees` / `TotalSellFees`), and the per-sale fee in the tax declaration table (allocated across consumed lots by proceeds, informational only).
- Fees in currencies other than EUR are retained in the transaction data but are not converted or stated in the fee totals.
- The selected cost basis for a lot is the larger of its FIFO acquisition cost and the applicable deemed cost (20% of proceeds for holdings under 3,650 days; 40% at or above 3,650 days).
- Monetary lot outputs and year aggregates are rounded to two decimals using midpoint-away-from-zero rounding.
- Crypto amounts, fiat amounts, rates, and fees must be finite and non-negative. Invalid values are rejected before processing.

This is an implementation contract, not tax advice. The deemed-cost policy and fee treatment (not included in cost/proceeds) and treatment of non-EUR fees must be confirmed by a tax-aware reviewer against applicable tax guidance before production use.
