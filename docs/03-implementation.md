# Этап 3: Реализация

## 1. Что сделано

- Рабочий `crm-api` (C#, REST, PostgreSQL runtime-хранилище)
- Полностью рабочий `telegram-webapp` (React, темы, экраны, интерактивная карта)
- PostgreSQL SQL-слой: схема, demo data, demo scenario, индексы, views, функции и триггеры
- Redis TTL-удержание автомобиля при бронировании
- Контейнеризация API, WebApp, PostgreSQL и Redis
- End-to-end демонстрационный сценарий бронирования, аренды, платежа и CRM-управления

## 2. Архитектура backend

Слои:
- `Domain` — сущности и инварианты
- `Application` — use cases и DTO
- `Infrastructure` — PostgreSQL repositories, Redis hold store и DI
- `Api` — контроллеры и middleware

Подход:
- методы и нейминг по OOP rules (`Find/Get/Try` semantics)
- бизнес-ошибки через custom exception
- guard clauses и валидация пользовательского ввода

## 3. Демо-данные

Сидируются:
- 3 пользователя,
- 3 подтверждённых водительских профиля,
- 4 машины,
- 1 активная бронь (демо),
- 1 завершённая поездка (для метрик CRM),
- 1 captured payment по завершённой поездке,
- тарифная политика.

## 4. Frontend

Экраны:
- Авторизация
- Карта (3D) + список машин
- Поездка
- Кошелёк
- CRM

Функции:
- демо-логин и обычный логин
- бронирование автомобиля с TTL
- старт/финиш аренды
- добавление route checkpoints
- создание платежа при финише поездки
- пополнение баланса
- редактирование тарифов и статусов машин
- CRM-просмотр бронирований, платежей и водительских профилей

## 5. Проверка

Проверено:
- `dotnet build` внутри контейнера SDK
- `npm run lint`
- `npm run build`
- `docker compose build`
- `docker compose up` + проверка endpoint-ов
