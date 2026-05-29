import { useEffect, useState } from "react";
import type { UserProfile } from "../types/contracts";
import { getPaymentCards } from "../constants/paymentCards";

interface WalletScreenProps {
  user: UserProfile;
  isBusy: boolean;
  onTopUp: (amount: number) => Promise<void>;
}

const quickTopUpAmounts = [300, 500, 1000, 2000];

export function WalletScreen({ user, isBusy, onTopUp }: WalletScreenProps) {
  const [walletNotice, setWalletNotice] = useState<string | null>(null);
  const paymentCards = getPaymentCards(user.id);

  useEffect(() => {
    if (!walletNotice) {
      return undefined;
    }

    const timeoutId = window.setTimeout(() => setWalletNotice(null), 2600);

    return () => window.clearTimeout(timeoutId);
  }, [walletNotice]);

  return (
    <section className="screen-content mobile-content-gap">
      <div className="panel wallet-panel">
        <div className="panel-header">
          <h2>Профиль и кошелёк</h2>
          <span className="status-chip">{user.status}</span>
        </div>

        <div className="wallet-balance">{user.balance.toFixed(2)} ₽</div>

        <div className="profile-summary">
          <div>
            <span>Пользователь</span>
            <b>{user.fullName}</b>
          </div>
          <div>
            <span>Телефон</span>
            <b>{user.phoneNumber}</b>
          </div>
        </div>

        <h3 className="section-title">Быстрое пополнение</h3>
        <div className="quick-actions">
          {quickTopUpAmounts.map((amount) => (
            <button
              key={amount}
              type="button"
              className="ghost-button"
              disabled={isBusy}
              onClick={() => onTopUp(amount)}
            >
              +{amount} ₽
            </button>
          ))}
        </div>
      </div>

      <div className="panel wallet-panel">
        <h3 className="section-title">Привязанные карты</h3>

        <div className="cards-list">
          {paymentCards.map((card) => (
            <article key={card.id} className={card.isPrimary ? "payment-card payment-card_primary" : "payment-card"}>
              <div>
                <span>{card.paymentSystem}</span>
                <b>{card.maskedPan}</b>
              </div>
              <div>
                <span>Банк</span>
                <b>{card.bankName}</b>
              </div>
              {card.isPrimary ? <small>Карта по умолчанию</small> : null}
            </article>
          ))}
        </div>

        {walletNotice ? <div className="drive-inline-notice" aria-live="polite">{walletNotice}</div> : null}

        <button
          type="button"
          className="ghost-button add-card-button"
          onClick={() => setWalletNotice("Добавление карты открывается отдельным платежным SDK. В демо показываем сценарий без реального эквайринга.")}
        >
          + Добавить карту (demo)
        </button>
      </div>
    </section>
  );
}
