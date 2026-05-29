# Этап 1: Проектирование доменной области

## 1. Бизнес-контекст

**Кибитка** — сервис краткосрочной аренды автомобилей через Telegram WebApp.

Цели системы:
- дать пользователю быстрый старт аренды на карте,
- вести биллинг поездки (unlock + минута + километр),
- дать оператору CRM-интерфейс для контроля парка, поездок и тарифов.

## 2. Основные use cases

- Вход пользователя (обычный или демо)
- Проверка водительского профиля
- Просмотр машин рядом
- Бронирование доступного автомобиля
- Старт аренды
- Получение маршрута и статуса активной поездки
- Завершение аренды с расчётом стоимости
- Создание платежа по завершённой поездке
- Пополнение баланса
- CRM: просмотр dashboard, тарифов, поездок, машин
- CRM: обновление тарифов
- CRM: перевод авто в `Available` / `Maintenance`

## 3. Сущности

- `UserAccount`
- `DriverProfile`
- `Car`
- `Booking`
- `Trip`
- `RouteCheckpoint`
- `Payment`
- `PricingPolicy`
- `GeoPoint` (value object)

## 4. Связи и ограничения

- `UserAccount` 1..1 -> 0..1 активная `Trip`
- `UserAccount` 1..1 -> 0..1 `DriverProfile`
- `UserAccount` 1..1 -> 0..1 активная `Booking`
- `Car` 1..1 -> 0..1 активная `Trip`
- `Car` 1..1 -> 0..1 активная `Booking`
- `Booking` 1..1 -> 0..1 `Trip`
- `Trip` 1..1 -> N `RouteCheckpoint`
- `Trip` 1..1 -> 0..1 `Payment`
- `PricingPolicy` используется для расчёта всех `Trip`

Ограничения:
- нельзя стартовать поездку с неактивным пользователем;
- нельзя стартовать поездку без подтверждённого водительского профиля;
- нельзя бронировать уже удержанный или недоступный автомобиль;
- нельзя стартовать вторую активную поездку;
- нельзя стартовать поездку на недоступной машине;
- нельзя завершать уже завершённую поездку;
- стоимость поездки и пополнение баланса должны быть положительными.

## 5. ER/UML (логическая)

```mermaid
classDiagram
    class UserAccount {
      +Guid Id
      +string FullName
      +string PhoneNumber
      +decimal Balance
      +UserStatus Status
      +Guid? ActiveTripId
      +TopUp(amount)
      +Charge(amount)
      +StartTrip(tripId)
      +FinishTrip()
    }

    class Car {
      +Guid Id
      +string Brand
      +string Model
      +string PlateNumber
      +CarStatus Status
      +int BatteryPercent
      +GeoPoint Location
      +Guid? AssignedUserId
      +Guid? AssignedTripId
      +StartTrip(userId, tripId)
      +CompleteTrip(location, battery)
      +SetMaintenance(location)
      +SetAvailable(location, battery)
    }

    class Trip {
      +Guid Id
      +Guid UserId
      +Guid CarId
      +DateTimeOffset StartedAt
      +DateTimeOffset? CompletedAt
      +TripStatus Status
      +decimal TotalPrice
      +double TotalDistanceKilometers
      +AddRouteCheckpoint(point, time)
      +Complete(time, price)
    }

    class RouteCheckpoint {
      +GeoPoint Position
      +DateTimeOffset Timestamp
    }

    class PricingPolicy {
      +decimal UnlockFee
      +decimal MinuteFee
      +decimal KilometerFee
      +CalculateTotalPrice(duration, distance)
    }

    UserAccount --> Trip : starts
    Car --> Trip : used in
    Trip --> RouteCheckpoint : contains
    Trip ..> PricingPolicy : billed by
```

## 6. Бизнес-правила

- Минимальный баланс для старта аренды: `150` ₽.
- Стоимость поездки: `unlock + minuteFee * minutes + kilometerFee * km`.
- `Find*` методы допускают `null`, `Get*` методы возвращают сущность или исключение.
- Ошибки бизнес-логики возвращаются как `BusinessRuleViolationException`.

## 7. Нефункциональные требования

- REST API < 300 ms на обычных запросах (локальная среда)
- SLA для основного сценария: ориентир `99.9%`
- Изоляция сервисов по контейнерам
- Читаемость и соблюдение code style (валидация аргументов, guard clauses, без magic numbers)
