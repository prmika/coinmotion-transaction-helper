export type FormatLanguage = "fi" | "en";

const locale = (lang: FormatLanguage) => (lang === "fi" ? "fi-FI" : "en-FI");

/** Shared EUR currency formatter (one per language), used by UI and FAQ. */
export const formatEur = (v: number, lang: FormatLanguage): string =>
  new Intl.NumberFormat(locale(lang), {
    style: "currency",
    currency: "EUR",
  }).format(v);
