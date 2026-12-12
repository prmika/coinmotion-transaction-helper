import { useEffect, useMemo, useRef, useState } from "react";
import "./App.css";
import AppHeader from "./AppHeader";
import BrokerModal from "../features/brokers/BrokerModal";
import DashboardPage from "./DashboardPage";
import FaqPage from "../features/faq/FaqPage";
import FeedbackForm from "../features/feedback/FeedbackForm";
import WelcomePage from "./WelcomePage";
import { translations, type Language } from "../i18n";
import { BROKERS, type BrokerId } from "../config/brokerConfigs";
import {
  beginLogin,
  completeLogin,
  getAccessToken,
  getTokenExpiresAt,
  isOidcConfigured,
  logout,
} from "../features/auth/auth";

function App() {
  const [activeBrokerId, setActiveBrokerId] = useState<BrokerId | null>(null);
  const [showFaq, setShowFaq] = useState(false);
  const faqToggleRef = useRef<HTMLButtonElement>(null);
  const [language, setLanguage] = useState<Language>("fi");
  const [accessToken, setAccessToken] = useState<string | null>(getAccessToken());
  const [authError, setAuthError] = useState<string | null>(null);

  useEffect(() => {
    document.documentElement.lang = language;
  }, [language]);

  useEffect(() => {
    completeLogin()
      .then((completed) => completed && setAccessToken(getAccessToken()))
      .catch((error: unknown) =>
        setAuthError(error instanceof Error ? error.message : "Login failed"),
      );
  }, []);

  useEffect(() => {
    if (!accessToken) return;
    const expiresAt = getTokenExpiresAt();
    if (expiresAt === null) return;
    const timer = window.setTimeout(
      () => setAccessToken(getAccessToken()),
      Math.max(0, expiresAt - Date.now()),
    );
    return () => window.clearTimeout(timer);
  }, [accessToken]);

  const apiBaseUrl = useMemo(() => {
    return (
      (import.meta.env.VITE_API_URL as string | undefined) ??
      "http://localhost:8000"
    );
  }, []);

  const t = translations[language];
  const oidcConfigured = isOidcConfigured();

  const handleLogin = async () => {
    try {
      setAuthError(null);
      await beginLogin();
    } catch (error) {
      setAuthError(error instanceof Error ? error.message : "Login failed");
    }
  };

  return (
    <div className="app">
      <aside className="test-notice" role="note" data-testid="test-notice">
        <strong>{t.app.testNotice.title}</strong>
        <ul>
          {t.app.testNotice.items.map((item) => (
            <li key={item}>{item}</li>
          ))}
        </ul>
      </aside>
      <AppHeader
        language={language}
        onLanguageChange={setLanguage}
        showFaq={showFaq}
        onToggleFaq={() => setShowFaq((v) => !v)}
        faqToggleRef={faqToggleRef}
        signedIn={Boolean(accessToken)}
        oidcConfigured={oidcConfigured}
        onLogin={() => void handleLogin()}
        onLogout={() => void logout().then(() => setAccessToken(null))}
      />

      {authError && (
        <p className="app__auth-error" role="alert">
          {authError}
        </p>
      )}

      {showFaq ? (
        <FaqPage
          language={language}
          onBack={() => {
            setShowFaq(false);
            faqToggleRef.current?.focus();
          }}
        />
      ) : accessToken ? (
        <DashboardPage
          language={language}
          onSelectCoinmotion={() => setActiveBrokerId("coinmotion")}
        />
      ) : (
        <WelcomePage
          language={language}
          oidcConfigured={oidcConfigured}
          onLogin={() => void handleLogin()}
        />
      )}

      <div className="app__feedback">
        <FeedbackForm apiBaseUrl={apiBaseUrl} language={language} />
      </div>

      <BrokerModal
        isOpen={activeBrokerId !== null}
        apiBaseUrl={apiBaseUrl}
        onClose={() => setActiveBrokerId(null)}
        language={language}
        brokerConfig={activeBrokerId ? BROKERS[activeBrokerId] : null}
        accessToken={accessToken}
      />
    </div>
  );
}

export default App;
