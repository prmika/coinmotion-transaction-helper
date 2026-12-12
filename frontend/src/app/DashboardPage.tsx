import { translations, type Language } from "../i18n";

type Props = {
  language: Language;
  onSelectCoinmotion: () => void;
};

export default function DashboardPage({ language, onSelectCoinmotion }: Props) {
  const t = translations[language].app;

  return (
    <main className="app__main app__main--dashboard">
      <div className="dashboard-intro">
        <p className="app__eyebrow">{t.dashboardEyebrow}</p>
        <h2>{t.dashboardTitle}</h2>
        <p>{t.dashboardDescription}</p>
      </div>
      <section className="section">
        <div className="section__heading">
          <h2>{t.brokersTitle}</h2>
        </div>
        <div className="broker-list">
          <button className="broker-item" type="button" onClick={onSelectCoinmotion}>
            <span className="broker-item__copy">
              <strong>Coinmotion</strong>
              <span>{t.coinmotionDescription}</span>
            </span>
            <span className="broker-tag broker-tag--active">{t.available}</span>
          </button>
          <div className="broker-item broker-item--disabled">
            <span>{t.moreBrokers}</span>
            <span className="broker-tag">{t.planned}</span>
          </div>
        </div>
      </section>
      <section className="section">
        <h2>{t.howItWorks}</h2>
        <ol className="steps">
          {t.steps.map((step) => <li key={step}>{step}</li>)}
        </ol>
      </section>
    </main>
  );
}
