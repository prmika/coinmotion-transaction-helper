import { getFaqItems } from "./faq";
import { translations, type Language } from "../../i18n";
import "./FaqPage.css";

type Props = {
  language: Language;
  onBack: () => void;
};

export default function FaqPage({ language, onBack }: Props) {
  const t = translations[language].app;

  return (
    <main className="app__main" aria-labelledby="faq-title">
      <section className="section faq">
        <button type="button" className="secondary faq__back" onClick={onBack}>
          <span aria-hidden="true">&larr;</span>
          {t.faqBack}
        </button>
        <h2 id="faq-title">{t.faqTitle}</h2>
        {getFaqItems(language).map((item) => (
          <details key={item.id} className="faq__item">
            <summary>{item.question}</summary>
            <p>{item.answer}</p>
          </details>
        ))}
      </section>
    </main>
  );
}
