# Cost calculation contract

The report service uses FIFO lots for each cryptocurrency.

- **Fees are stated separately (owner decision, issue #54).** EUR purchase fees are NOT added to acquisition cost and EUR selling fees are NOT deducted from sale proceeds. Gain/loss = proceeds − cost basis used (FIFO or deemed cost). Fees are entered separately in OmaVero; the PDF yearly summary states "Buy Fees (EUR)" and "Sell Fees (EUR)" per year (summed in the year of the transaction). Per-lot `Fee` on sell rows is an informational pro-rata allocation of the sale fee and is not used in the gain math.
- Fees in currencies other than EUR are retained in the transaction data but are not converted, summed, or included anywhere in the calculation.
- The selected cost basis for a lot is the larger of its FIFO acquisition cost and the applicable deemed cost (20% of proceeds for holdings under ten calendar years; 40% at or above ten calendar years).
- Monetary lot outputs and year aggregates are rounded to two decimals using midpoint-away-from-zero rounding.
- Crypto amounts, fiat amounts, rates, and fees must be finite and non-negative. Invalid values are rejected before processing.

This is an implementation contract, not tax advice. The deemed-cost policy and treatment of non-EUR fees should be reviewed against applicable tax guidance before production use.
