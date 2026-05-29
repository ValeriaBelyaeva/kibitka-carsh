import { useState } from "react";
import type { FormEvent } from "react";

interface AuthScreenProps {
  isLoading: boolean;
  isTelegram: boolean;
  errorMessage: string;
  onDemoLogin: () => Promise<void>;
  onLogin: (phoneNumber: string, pinCode: string) => Promise<void>;
}

export function AuthScreen({ isLoading, isTelegram, errorMessage, onDemoLogin, onLogin }: AuthScreenProps) {
  const [phoneNumber, setPhoneNumber] = useState("+79990000000");
  const [pinCode, setPinCode] = useState("0000");

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    await onLogin(phoneNumber, pinCode);
  }

  return (
    <section className="auth-screen">
      <div className="brand-card">
        <div className="brand-logo" aria-hidden>
          <div className="brand-logo__roof" />
          <div className="brand-logo__body" />
        </div>
        <h1>Кибитка Драйв</h1>
        <p>Каршеринг в Telegram WebApp формате: карта рядом, бронь на 10 минут, поездка и оплата в одном сценарии.</p>
        <p className="platform-chip">{isTelegram ? "Запущено в Telegram" : "Локальный браузерный режим"}</p>
      </div>

      <form className="auth-form" onSubmit={handleSubmit}>
        <label>
          Телефон
          <input
            value={phoneNumber}
            onChange={(event) => setPhoneNumber(event.target.value)}
            placeholder="+79990000000"
            autoComplete="tel"
            required
          />
        </label>

        <label>
          PIN
          <input
            value={pinCode}
            onChange={(event) => setPinCode(event.target.value)}
            placeholder="0000"
            autoComplete="one-time-code"
            required
          />
        </label>

        <button type="submit" className="primary-button" disabled={isLoading}>
          {isLoading ? "Вход..." : "Войти"}
        </button>

        <button type="button" className="ghost-button" onClick={onDemoLogin} disabled={isLoading}>
          {isLoading ? "Загрузка..." : "Войти в демо-аккаунт"}
        </button>

        {errorMessage ? <div className="error-text">{errorMessage}</div> : null}

        <div className="auth-tip">
          Демо: <b>+79990000000 / 0000</b>. Для остальных сидированных пользователей: PIN <b>1234</b>.
        </div>
      </form>
    </section>
  );
}
