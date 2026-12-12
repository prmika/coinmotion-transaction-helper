import { BROKERS } from "../config/brokerConfigs";
import { translations, type Language } from "../i18n";

type Props = {
  language: Language;
  oidcConfigured: boolean;
  onLogin: () => void;
};

export default function WelcomePage({ language, oidcConfigured, onLogin }: Props) {
  const t = translations[language].app;

  return (
    <main className="app__main app__main--welcome">
      <section className="welcome">
        <div className="welcome__intro">
          <p className="app__eyebrow">{t.welcomeEyebrow}</p>
          <h2>{t.welcomeTitle}</h2>
          <p className="welcome__description">{t.welcomeDescription}</p>
          <div className="welcome__actions">
            <button
              type="button"
              className="primary welcome__login"
              disabled={!oidcConfigured}
              onClick={onLogin}
            >
              {t.logIn}
              <span aria-hidden="true">-&gt;</span>
            </button>
            {!oidcConfigured && (
              <p className="welcome__config-note">{t.oidcNotConfigured}</p>
            )}
          </div>
        </div>
        <div className="welcome__details">
          <div className="welcome__guide">
            <h3>{t.howItWorks}</h3>
            <ol className="steps">
              {t.steps.map((step) => <li key={step}>{step}</li>)}
            </ol>
          </div>
          <div className="welcome__brokers">
            <h3>{t.brokersTitle}</h3>
            <ul className="welcome__broker-list">
              {Object.values(BROKERS)
                .filter((broker) => broker.apiEndpoint)
                .map((broker) => (
                  <li key={broker.id}>
                    <span>{broker.name}</span>
                    <span className="broker-tag broker-tag--active">{t.available}</span>
                  </li>
                ))}
            </ul>
            <p className="welcome__more-brokers">{t.moreBrokers}</p>
          </div>
        </div>
      </section>
      <p className="welcome__footnote">{t.welcomeFootnote}</p>
    </main>
  );
}
