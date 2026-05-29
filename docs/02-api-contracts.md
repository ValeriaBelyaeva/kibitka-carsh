# Этап 2: Проектирование API и контрактов

## 1. Декомпозиция

В реализации используются 2 самостоятельных сервиса по контейнерам:
- `crm-api` (C#) — доменная логика + CRM + публичные endpoint-ы WebApp
- `telegram-webapp` (React) — клиентское приложение

Внутри `crm-api` выделены bounded contexts:
- Users/Wallet
- Cars
- Trips/Rentals
- Billing/Pricing

## 2. Public API (для Telegram WebApp)

- `POST /api/public/auth/demo-login`
- `POST /api/public/auth/login`
- `GET /api/public/cars?includeUnavailable={bool}`
- `GET /api/public/cars/{carId}`
- `POST /api/public/bookings`
- `GET /api/public/bookings/active/{userId}`
- `POST /api/public/bookings/cancel`
- `POST /api/public/rentals/start`
- `POST /api/public/rentals/finish`
- `POST /api/public/rentals/checkpoints`
- `GET /api/public/trips/active/{userId}`
- `GET /api/public/trips/{tripId}`
- `GET /api/public/trips/{tripId}/route`
- `GET /api/public/wallet/{userId}`
- `POST /api/public/wallet/top-up`

## 3. CRM API

- `GET /api/crm/dashboard`
- `GET /api/crm/users`
- `GET /api/crm/cars`
- `PUT /api/crm/cars/status`
- `GET /api/crm/bookings`
- `GET /api/crm/trips`
- `GET /api/crm/payments`
- `GET /api/crm/payments/{paymentId}`
- `GET /api/crm/driver-profiles`
- `POST /api/crm/driver-profiles`
- `PUT /api/crm/driver-profiles/{profileId}`
- `POST /api/crm/driver-profiles/{profileId}/verify`
- `POST /api/crm/driver-profiles/{profileId}/reject`
- `GET /api/crm/pricing`
- `PUT /api/crm/pricing`

## 4. DTO/контракты (пример)

`POST /api/public/rentals/start`

Request:
```json
{
  "userId": "7d6aa64c-38c4-4d74-8a46-4fa45510dce7",
  "carId": "d95dd3fb-5c4b-467e-a7fb-a5f26f6d6aa3"
}
```

Response:
```json
{
  "user": {
    "id": "...",
    "fullName": "Demo Rider",
    "balance": 2800,
    "status": "Active"
  },
  "trip": {
    "id": "...",
    "status": "InProgress",
    "totalDistanceKilometers": 0,
    "routePoints": []
  }
}
```

## 5. Ошибки

Ошибка оформляется как единый JSON:
```json
{
  "statusCode": 409,
  "errorType": "BusinessRuleViolationException",
  "message": "User already has an active trip.",
  "timestampUtc": "2026-05-15T23:00:00.0000000+00:00"
}
```

Коды:
- `400` — невалидный ввод
- `404` — сущность не найдена
- `409` — конфликт бизнес-правил
- `500` — внутренняя ошибка

## 6. Sequence diagrams

Старт аренды:

```mermaid
sequenceDiagram
    participant U as User WebApp
    participant B as Booking API
    participant A as CRM API
    participant R as Rental Service
    U->>B: POST /public/bookings
    B-->>U: Active booking with TTL
    U->>A: POST /public/rentals/start
    A->>R: StartRental(userId, carId)
    R->>R: Validate user/driver profile/car/booking
    R->>R: Confirm booking + create Trip + set statuses
    R-->>A: RentalStartResult
    A-->>U: 200 OK + trip payload
```

Финиш аренды:

```mermaid
sequenceDiagram
    participant U as User WebApp
    participant A as CRM API
    participant R as Rental Service
    participant P as Pricing Policy
    U->>A: POST /public/rentals/finish
    A->>R: FinishRental(userId, tripId)
    R->>P: CalculateTotalPrice(duration, distance)
    R->>R: Complete trip, charge wallet, release car, create payment
    R-->>A: RentalFinishResult
    A-->>U: 200 OK + bill
```

## 7. OpenAPI

Runtime OpenAPI доступен по адресу:
- `/openapi/v1.json`
