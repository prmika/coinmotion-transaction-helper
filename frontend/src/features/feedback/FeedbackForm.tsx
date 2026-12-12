import { useState, type FormEvent } from "react";
import { translations, type Language } from "../../i18n";
import "./FeedbackForm.css";

interface Props {
  apiBaseUrl: string;
  language: Language;
}

type Status = "idle" | "sending" | "sent" | "error" | "rateLimited" | "rejected";

const MAX_MESSAGE = 2000;

export default function FeedbackForm({ apiBaseUrl, language }: Props) {
  const t = translations[language].feedback;
  const [category, setCategory] = useState("general");
  const [message, setMessage] = useState("");
  const [email, setEmail] = useState("");
  const [status, setStatus] = useState<Status>("idle");

  const submit = async (event: FormEvent) => {
    event.preventDefault();
    setStatus("sending");
    try {
      // Only the three form fields and the UI language are sent. No files, no report data.
      const response = await fetch(`${apiBaseUrl}/feedback`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ category, message, email, language }),
      });
      if (response.ok) {
        setStatus("sent");
        setMessage("");
        setEmail("");
      } else if (response.status === 429) {
        setStatus("rateLimited");
      } else if (response.status === 400) {
        setStatus("rejected");
      } else {
        setStatus("error");
      }
    } catch {
      setStatus("error");
    }
  };

  return (
    <section className="section feedback" aria-labelledby="feedback-title">
      <h2 id="feedback-title">{t.title}</h2>
      <p className="feedback__note">{t.privacyNote}</p>
      <form className="feedback__form" onSubmit={(e) => void submit(e)}>
        <label>
          {t.categoryLabel}
          <select value={category} onChange={(e) => setCategory(e.target.value)}>
            <option value="bug">{t.categories.bug}</option>
            <option value="feature">{t.categories.feature}</option>
            <option value="general">{t.categories.general}</option>
          </select>
        </label>
        <label>
          {t.messageLabel}
          <textarea
            value={message}
            maxLength={MAX_MESSAGE}
            minLength={5}
            rows={5}
            required
            onChange={(e) => setMessage(e.target.value)}
          />
        </label>
        <label>
          {t.emailLabel}
          <input
            type="email"
            value={email}
            maxLength={254}
            autoComplete="email"
            onChange={(e) => setEmail(e.target.value)}
          />
        </label>
        <button type="submit" className="primary" disabled={status === "sending"}>
          {t.submit}
        </button>
        {status !== "idle" && status !== "sending" && (
          <p role={status === "sent" ? "status" : "alert"}>{t.status[status]}</p>
        )}
      </form>
    </section>
  );
}
