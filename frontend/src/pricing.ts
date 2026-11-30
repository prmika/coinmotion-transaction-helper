import { PRICING_CONFIG } from "./config/pricingConfig.ts";

export type Quote = {
  transactions: number;
  averageValueEur: number;
  baseEur: number;
  variableEur: number;
  totalEur: number;
};

const round2 = (v: number) => Math.round(v * 100) / 100;

/** total = base + max(minVariable, alpha * n^exponent * avg) */
export function computeQuote(
  transactions: number,
  totalVolumeEur: number,
  config: typeof PRICING_CONFIG = PRICING_CONFIG,
): Quote {
  const n = Math.max(0, transactions);
  const avg = n > 0 ? totalVolumeEur / n : 0;
  const raw = config.alpha * Math.pow(n, config.exponent) * avg;
  const baseEur = round2(config.baseFeeEur);
  const variableEur = round2(Math.max(config.minVariableEur, raw));
  return {
    transactions: n,
    averageValueEur: round2(avg),
    baseEur,
    variableEur,
    totalEur: round2(baseEur + variableEur),
  };
}
