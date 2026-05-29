export interface PaymentCardView {
  id: string;
  maskedPan: string;
  paymentSystem: string;
  bankName: string;
  isPrimary: boolean;
}

const cardsByUserId: Record<string, PaymentCardView[]> = {
  "7d6aa64c-38c4-4d74-8a46-4fa45510dce7": [
    {
      id: "card-demo-1",
      maskedPan: "**** 2941",
      paymentSystem: "MIR",
      bankName: "Т-Банк",
      isPrimary: true,
    },
    {
      id: "card-demo-2",
      maskedPan: "**** 1188",
      paymentSystem: "VISA",
      bankName: "СберБанк",
      isPrimary: false,
    },
  ],
  "f9e96ac4-f46c-4e31-ba51-37e276b397be": [
    {
      id: "card-ivan-1",
      maskedPan: "**** 0132",
      paymentSystem: "MIR",
      bankName: "Альфа-Банк",
      isPrimary: true,
    },
  ],
  "3e951249-89ba-41b6-a2b2-7d72f5597524": [
    {
      id: "card-olga-1",
      maskedPan: "**** 4208",
      paymentSystem: "VISA",
      bankName: "Газпромбанк",
      isPrimary: true,
    },
  ],
};

export function getPaymentCards(userId: string): PaymentCardView[] {
  return cardsByUserId[userId] ?? [];
}
