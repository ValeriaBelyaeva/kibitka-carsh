# Соответствие техническому заданию

Источник требований: `kibitka_technical_assignment_for_approval.docx`.

## 1. Предметная область

Проект приведён к модели краткосрочной аренды автомобиля:

- пользователь (`users`, `UserAccount`);
- водительский профиль (`driver_profiles`, `DriverProfile`);
- автомобиль (`cars`, `Car`);
- тариф (`tariffs`, `PricingPolicy`);
- бронирование (`bookings`, `Booking`);
- поездка (`trips`, `Trip`);
- маршрутные точки (`trip_checkpoints`, `RouteCheckpoint`);
- платёж (`payments`, `Payment`).

## 2. PostgreSQL

SQL-слой находится в каталоге `database`:

- `01_schema.sql` — нормализованная схема PostgreSQL;
- `02_demo_data.sql` — демонстрационные пользователи, водительские профили, тариф и автомобили;
- `03_demo_scenario.sql` — демонстрационный сценарий бронирования, старта поездки, завершения, расчёта стоимости и платежа.

В схеме реализованы:

- первичные ключи (`PRIMARY KEY`);
- внешние ключи (`REFERENCES`);
- `NOT NULL`, `UNIQUE`, `CHECK` ограничения;
- частичные уникальные индексы для активных бронирований и активных поездок;
- индексы для поиска доступных автомобилей, истории поездок пользователя и активных бронирований;
- представления `v_available_cars`, `v_trip_history`, `v_car_usage_analytics`;
- функции `calculate_trip_price`, `expire_old_bookings`;
- триггеры изменения статусов бронирования, поездки, автомобиля и обновления `updated_at`.

## 3. Redis

Redis используется как key-value хранилище временного удержания автомобиля при бронировании.

Ключ удержания:

```text
kibitka:booking-hold:car:{carId}
```

Значение:

```text
{userId}:{bookingId}
```

TTL по умолчанию: 10 минут (`Redis__BookingHoldTtlMinutes` в Docker Compose). Если Redis connection string не задан, backend использует in-memory fallback для локального запуска без внешней инфраструктуры.

## 4. API

Добавлены endpoint-ы, закрывающие новые сущности ТЗ:

Public:

- `POST /api/public/bookings` — создать бронирование;
- `GET /api/public/bookings/active/{userId}` — получить активную бронь;
- `POST /api/public/bookings/cancel` — отменить бронь;
- существующий `POST /api/public/rentals/start` подтверждает активную бронь и начинает поездку;
- существующий `POST /api/public/rentals/finish` завершает поездку, рассчитывает стоимость и создаёт платёж.

CRM:

- `GET /api/crm/driver-profiles`;
- `GET /api/crm/driver-profiles/{profileId}`;
- `POST /api/crm/driver-profiles`;
- `PUT /api/crm/driver-profiles/{profileId}`;
- `POST /api/crm/driver-profiles/{profileId}/verify`;
- `POST /api/crm/driver-profiles/{profileId}/reject`;
- `GET /api/crm/bookings`;
- `GET /api/crm/payments`;
- `GET /api/crm/payments/{paymentId}`.

## 5. Демонстрационный сценарий

Frontend теперь ведёт пользователя по сценарию ТЗ:

1. вход в демо-аккаунт;
2. проверка водительского профиля на backend;
3. активная бронь автомобиля с TTL;
4. старт поездки из брони;
5. движение по маршруту с checkpoint-ами;
6. завершение поездки;
7. расчёт стоимости;
8. создание платежа;
9. отображение бронирований, водительских профилей и платежей в CRM.

## 6. Локальный запуск

`docker-compose.yml` поднимает четыре сервиса:

- `postgres` — PostgreSQL с автозагрузкой SQL-скриптов из `database`;
- `redis` — Redis для TTL-удержаний;
- `crm-api` — ASP.NET Core API;
- `telegram-webapp` — React WebApp через nginx.

Команда запуска:

```bash
cd frontend
npm install
npm run build
cd ..
docker compose up --build
```

## 7. Ограничения прототипа

- Runtime API использует PostgreSQL repositories. Для production остаётся добавить миграции, транзакционный Unit of Work и role-based authorization.
- Авторизация демонстрационная: access token создаётся, но JWT/role-based authorization пока не включены.
- Автоматическое истечение Redis TTL дополняется проверкой статуса при запросах API; отдельного background worker для expire-job пока нет.
