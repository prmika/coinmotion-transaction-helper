import type { RefObject } from "react";
import { translations, type Language } from "../i18n";

type Props = {
  language: Language;
  onLanguageChange: (language: Language) => void;
  showFaq: boolean;
  onToggleFaq: () => void;
  faqToggleRef: RefObject<HTMLButtonElement | null>;
  signedIn: boolean;
  oidcConfigured: boolean;
  onLogin: () => void;
  onLogout: () => void;
};

export default function AppHeader({
  language,
  onLanguageChange,
  showFaq,
  onToggleFaq,
  faqToggleRef,
  signedIn,
  oidcConfigured,
  onLogin,
  onLogout,
}: Props) {
  const t = translations[language].app;

  return (
    <header className="app__header">
      <div className="app__brand">
        <span className="app__brand-mark" aria-hidden="true">CT</span>
        <div>
          <p className="app__eyebrow">{t.brandEyebrow}</p>
          <h1>{t.title}</h1>
        </div>
      </div>
      <div className="app__header-actions">
        <div
          className="language-toggle"
          role="group"
          aria-label={t.languageLabel}
        >
          <button
            type="button"
            className={language === "fi" ? "active" : ""}
            aria-pressed={language === "fi"}
            onClick={() => onLanguageChange("fi")}
          >
            FI
          </button>
          <button
            type="button"
            className={language === "en" ? "active" : ""}
            aria-pressed={language === "en"}
            onClick={() => onLanguageChange("en")}
          >
            EN
          </button>
        </div>
        <button
          type="button"
          className="header-login"
          ref={faqToggleRef}
          aria-pressed={showFaq}
          onClick={onToggleFaq}
        >
          {t.faqLink}
        </button>
        {signedIn ? (
          <details className="account-menu">
            <summary className="account-menu__trigger">
              <span className="account-menu__avatar" aria-hidden="true">
                U
              </span>
              <span>{t.accountLabel}</span>
              <span className="account-menu__caret" aria-hidden="true" />
            </summary>
            <div className="account-menu__panel">
              <p className="account-menu__status">
                <span className="account-menu__status-dot" aria-hidden="true" />
                {t.signedIn}
              </p>
              <button
                type="button"
                className="account-menu__logout"
                onClick={onLogout}
              >
                {t.logOut}
              </button>
            </div>
          </details>
        ) : oidcConfigured ? (
          <button type="button" className="header-login" onClick={onLogin}>
            {t.logIn}
          </button>
        ) : null}
      </div>
    </header>
  );
}
