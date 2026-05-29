# Kibitka: carsharing WebApp + CRM API

Демо-проект каршеринга **«Кибитка»**, приведённый к техническому заданию:

- ASP.NET Core CRM/Public API (`crm-api`);
- React Telegram WebApp (`telegram-webapp`);
- PostgreSQL-схема с SQL-скриптами, ограничениями, индексами, views, функциями и триггерами;
- Redis как key-value хранилище для временного удержания автомобиля при бронировании;
- демонстрационный сценарий: пользователь → водительский профиль → бронь → старт поездки → маршрут → финиш → расчёт стоимости → платёж.

## Технологии

- Backend: ASP.NET Core (`net10.0`), слои `Domain/Application/Infrastructure/Api`
- Frontend: React + TypeScript + Vite + MapLibre GL
- Database: PostgreSQL
- NoSQL: Redis TTL key-value holds
- Контейнеры: Docker Compose

## Демо-учётка

- Телефон: `+79990000000`
- PIN: `0000`
- Для остальных сидированных пользователей: PIN `1234`

После входа демо-пользователь выбирает доступный автомобиль, создаёт бронь с TTL и стартует поездку из бронирования.

## Быстрый запуск

1. Соберите frontend-артефакты:

```bash
cd frontend
npm install
npm run build
cd ..
```

2. Поднимите инфраструктуру, API и WebApp:

```bash
docker compose up --build
```

3. Откройте:

- WebApp: [http://localhost:4173](http://localhost:4173)
- API: [http://localhost:8080](http://localhost:8080)
- OpenAPI: [http://localhost:8080/openapi/v1.json](http://localhost:8080/openapi/v1.json)
- PostgreSQL: `localhost:5432`, database/user/password: `kibitka/kibitka/kibitka`
- Redis: `localhost:6379`

## Что реализовано по ТЗ

- Хранение предметной области в SQL-схеме: пользователи, водительские профили, автомобили, тарифы, бронирования, поездки, маршрутные точки и платежи.
- CRUD/API для ключевых runtime-сущностей: бронирования, водительские профили, платежи, тарифы, статусы автомобилей, поездки и пользователи CRM.
- Нормализованная PostgreSQL-схема с `PRIMARY KEY`, `FOREIGN KEY`, `NOT NULL`, `UNIQUE`, `CHECK`.
- Индексы для доступных автомобилей, истории поездок пользователя и активных бронирований.
- Views: `v_available_cars`, `v_trip_history`, `v_car_usage_analytics`.
- Функции/триггеры: расчёт стоимости поездки, истечение бронирований, обновление статусов автомобиля/брони/поездки.
- Redis TTL для удержания автомобиля при бронировании.
- WebApp-сценарий: бронь → старт → движение по маршруту → финиш → платёж.
- CRM-вкладки: dashboard, машины, брони, поездки, платежи, пользователи, водительские профили, тарифы.

## SQL-слой

Каталог `database`:

- `01_schema.sql` — схема PostgreSQL, индексы, views, функции и триггеры;
- `02_demo_data.sql` — демонстрационные пользователи, водительские профили, тарифы, автомобили;
- `03_demo_scenario.sql` — SQL-демонстрация полного сценария аренды и платежа.

Скрипты автоматически применяются контейнером PostgreSQL при первом создании volume `postgres-data`.

## Redis

Backend использует Redis-ключи вида:

```text
kibitka:booking-hold:car:{carId}
```

Значение:

```text
{userId}:{bookingId}
```

TTL по умолчанию: `10` минут. Если `Redis__ConnectionString` не задан, API использует in-memory fallback, чтобы локальная разработка не зависела от Redis.

## API

Public API:

- `POST /api/public/auth/demo-login`
- `POST /api/public/auth/login`
- `GET /api/public/cars?includeUnavailable={bool}`
- `POST /api/public/bookings`
- `GET /api/public/bookings/active/{userId}`
- `POST /api/public/bookings/cancel`
- `POST /api/public/rentals/start`
- `POST /api/public/rentals/finish`
- `POST /api/public/rentals/checkpoints`
- `GET /api/public/trips/active/{userId}`
- `GET /api/public/wallet/{userId}`
- `POST /api/public/wallet/top-up`

CRM API:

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

## Структура

- `backend/Kibitka.Crm.Domain` — сущности и бизнес-правила
- `backend/Kibitka.Crm.Application` — use cases, DTO, контракты
- `backend/Kibitka.Crm.Infrastructure` — PostgreSQL repositories, Redis hold store, DI
- `backend/Kibitka.Crm.Api` — REST API контроллеры
- `frontend` — Telegram WebApp (React)
- `database` — PostgreSQL SQL-скрипты
- `docs` — проектная документация и матрица соответствия ТЗ

## Ограничения прототипа

- Runtime API использует PostgreSQL repositories. Следующий production-шаг — добавить миграции, транзакционный Unit of Work и полноценную авторизацию.
- Авторизация демонстрационная: access token создаётся, но JWT/role-based authorization не включены.
- MapLibre использует внешний стиль карты, поэтому для карты нужен доступ к интернету.
