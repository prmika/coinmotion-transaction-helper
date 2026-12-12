import { PRICING_CONFIG } from "./pricingConfig.ts";
import { formatEur } from "../../shared/format.ts";
import { computeQuote } from "./pricing.ts";

export type PricingExplanationLanguage = "fi" | "en";
export type PricingExplanation = {
  title: string;
  intro: string;
  baseLine: string;
  variableLine: string;
  minimumLine: string;
  examplesTitle: string;
  examples: string[];
  note: string;
};

// [transactions, average value EUR]; one small (minimum applies) and one larger.
export const PRICING_EXAMPLES: ReadonlyArray<readonly [number, number]> = [
  [10, 100],
  [500, 2000],
];

/** Pre-upload pricing text. All numbers derive from PRICING_CONFIG / computeQuote. */
export function getPricingExplanation(
  lang: PricingExplanationLanguage,
  config: typeof PRICING_CONFIG = PRICING_CONFIG,
): PricingExplanation {
  const eur = (v: number) => formatEur(v, lang);
  const base = eur(config.baseFeeEur);
  const minVar = eur(config.minVariableEur);
  const minTotal = eur(config.baseFeeEur + config.minVariableEur);
  const examples = PRICING_EXAMPLES.map(([n, avg]) => {
    const q = computeQuote(n, n * avg, config);
    return lang === "fi"
      ? `${n} tapahtumaa, keskiarvo ${eur(avg)}: perusmaksu ${eur(q.baseEur)} + muuttuva osa ${eur(q.variableEur)} = ${eur(q.totalEur)}`
      : `${n} transactions, average ${eur(avg)}: base fee ${eur(q.baseEur)} + variable part ${eur(q.variableEur)} = ${eur(q.totalEur)}`;
  });
  if (lang === "fi") {
    return {
      title: "Näin hinta muodostuu",
      intro: "Hinta lasketaan perusmaksusta ja muuttuvasta osasta.",
      baseLine: `Perusmaksu: ${base}.`,
      variableLine:
        "Muuttuva osa kasvaa tapahtumien määrän ja keskimääräisen arvon mukana.",
      minimumLine: `Muuttuva osa on vähintään ${minVar}, joten pienin hinta on ${minTotal}.`,
      examplesTitle: "Esimerkkejä",
      examples,
      note: "Näet tarkan hinta-arvion ennen raportin lataamista.",
    };
  }
  return {
    title: "How the price is calculated",
    intro: "The price is a base fee plus a variable part.",
    baseLine: `Base fee: ${base}.`,
    variableLine:
      "The variable part grows with the number of transactions and their average value.",
    minimumLine: `The variable part is at least ${minVar}, so the minimum price is ${minTotal}.`,
    examplesTitle: "Examples",
    examples,
    note: "You see the exact quote before downloading the report.",
  };
}
