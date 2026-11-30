import { PRICING_CONFIG } from "./config/pricingConfig.ts";

export type FaqLanguage = "fi" | "en";
export type FaqItem = { id: string; question: string; answer: string };

// Mirrors backend ReportRetention:Ttl default (appsettings.json). Informational only.
export const REPORT_TTL_MINUTES = 30;

const eur = (v: number, lang: FaqLanguage) =>
  new Intl.NumberFormat(lang === "fi" ? "fi-FI" : "en-FI", {
    style: "currency",
    currency: "EUR",
  }).format(v);

/** FAQ content. Pricing numbers come from PRICING_CONFIG (same as the quote). */
export function getFaqItems(
  lang: FaqLanguage,
  pricing: typeof PRICING_CONFIG = PRICING_CONFIG,
  ttlMinutes: number = REPORT_TTL_MINUTES,
): FaqItem[] {
  const base = eur(pricing.baseFeeEur, lang);
  const min = eur(pricing.minVariableEur, lang);
  if (lang === "fi") {
    return [
      {
        id: "pricing",
        question: "Paljonko palvelu maksaa?",
        answer: `Hinta on perusmaksu ${base} sekä muuttuva osa, joka riippuu tapahtumien määrästä ja keskimääräisestä arvosta. Muuttuva osa on vähintään ${min}. Näet hinta-arvion ennen raportin lataamista.`,
      },
      {
        id: "exports",
        question: "Mitä vientitiedostoja tuetaan?",
        answer:
          "Tällä hetkellä vain Coinmotionin CSV-vienti. Lataa koko ajanjakson täydellinen vienti (ostot, myynnit, siirrot ja kulut). Muita välittäjiä ei ole vielä tuettu.",
      },
      {
        id: "retention",
        question: "Kuinka kauan tietojani säilytetään?",
        answer: `Luotu raportti säilyy palvelimen muistissa enintään ${ttlMinutes} minuuttia tai kunnes lataat sen. Vanhentuneet raportit poistetaan automaattisesti.`,
      },
      {
        id: "deletion",
        question: "Miten tietoni poistetaan?",
        answer:
          "Raportti poistetaan latauksen jälkeen ja viimeistään säilytysajan päätyttyä. Erillistä käyttäjätiliin liittyvää raporttiarkistoa ei ole.",
      },
      {
        id: "disclaimer",
        question: "Mitä vastuuvapauslauseke tarkoittaa?",
        answer:
          "Palvelu on testikäytössä eikä anna verotus- tai sijoitusneuvontaa. Laskelmat voivat sisältää virheitä. Tarkista raportti ja vastaa itse veroilmoituksesi tiedoista.",
      },
    ];
  }
  return [
    {
      id: "pricing",
      question: "How much does it cost?",
      answer: `The price is a base fee of ${base} plus a variable part that depends on the number of transactions and their average value. The variable part is at least ${min}. You see a quote before downloading the report.`,
    },
    {
      id: "exports",
      question: "Which exports are supported?",
      answer:
        "Currently only the Coinmotion CSV export. Upload the complete export for the whole period (buys, sales, transfers, and fees). Other brokers are not supported yet.",
    },
    {
      id: "retention",
      question: "How long is my data kept?",
      answer: `A generated report is kept in server memory for at most ${ttlMinutes} minutes or until you download it. Expired reports are deleted automatically.`,
    },
    {
      id: "deletion",
      question: "How is my data deleted?",
      answer:
        "The report is deleted after download and at the latest when the retention time ends. There is no separate report archive tied to your account.",
    },
    {
      id: "disclaimer",
      question: "What does the disclaimer mean?",
      answer:
        "The service is in test use and does not provide tax or investment advice. Calculations may contain errors. Review the report and remain responsible for the figures in your tax return.",
    },
  ];
}
