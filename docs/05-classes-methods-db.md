# Архитектура классов, методов и БД

## 1. Core классы (Domain)

### `Car`
Назначение: агрегат автомобиля в каршеринге.

Ключевые поля:
- `Id`, `Brand`, `Model`, `PlateNumber`
- `BatteryPercent`, `Status`, `Location`
- `AssignedUserId`, `AssignedTripId`

Ключевые методы:
- `StartTrip(userId, tripId)` — перевести машину в состояние `OnTrip`
- `CompleteTrip(location, batteryPercent)` — завершить аренду и освободить машину
- `SetMaintenance(location)` — отправить машину в сервис
- `SetAvailable(location, batteryPercent)` — вернуть в доступные
- `UpdateLocation(location)` — обновить текущую точку

### `UserAccount`
Назначение: аккаунт пользователя + баланс.

Ключевые поля:
- `Id`, `FullName`, `PhoneNumber`
- `Balance`, `Status`, `ActiveTripId`

Ключевые методы:
- `EnsureCanStartTrip(minimalBalance)`
- `StartTrip(tripId)` / `FinishTrip()`
- `Charge(amount)` / `TopUp(amount)`

### `DriverProfile`
Назначение: водительский профиль пользователя и результат проверки прав.

Ключевые поля:
- `Id`, `UserId`, `LicenseNumber`
- `LicenseIssuedAt`, `LicenseExpiresAt`
- `Status`, `VerifiedAt`, `RejectionReason`

Ключевые методы:
- `EnsureVerified(today)`
- `UpdateLicense(...)`
- `Verify(verifiedAt)` / `Reject(reason)`

### `Booking`
Назначение: временное бронирование автомобиля перед стартом поездки.

Ключевые поля:
- `Id`, `UserId`, `CarId`
- `Status`, `CreatedAt`, `ExpiresAt`
- `ConfirmedAt`, `CancelledAt`

Ключевые методы:
- `EnsureActive(now)`
- `Confirm(confirmedAt)`
- `Cancel(cancelledAt)`
- `Expire(expiredAt)`

### `Trip`
Назначение: поездка пользователя на автомобиле.

Ключевые поля:
- `Id`, `UserId`, `CarId`
- `StartedAt`, `CompletedAt`, `Status`
- `TotalPrice`, `TotalDistanceKilometers`
- `RouteCheckpoints`

Ключевые методы:
- `AddRouteCheckpoint(point, timestamp)`
- `Complete(completedAt, totalPrice)`
- `Cancel(cancelledAt)`

### `PricingPolicy`
Назначение: тарифная политика.

Ключевые поля:
- `UnlockFee`, `MinuteFee`, `KilometerFee`

Ключевые методы:
- `CalculateTotalPrice(tripDuration, distanceKilometers)`
- `Update(unlockFee, minuteFee, kilometerFee)`

### `Payment`
Назначение: фиксация платежа по завершённой поездке.

Ключевые поля:
- `Id`, `TripId`, `UserId`
- `Amount`, `Status`, `PaymentMethod`
- `ProviderReference`, `CreatedAt`, `CapturedAt`

Ключевые методы:
- `Capture(providerReference, capturedAt)`
- `Fail(providerReference)`

## 2. Application сервисы

### `AuthApplicationService`
Сценарии:
- `LoginDemoAccount()`
- `Login(request)`

### `CarsApplicationService`
Сценарии:
- `GetAvailableCars()`
- `GetAllCars()`
- `GetCar(carId)`

### `RentalApplicationService`
Сценарии:
- `StartRental(request)`
- `FinishRental(request)`
- `FindActiveTrip(userId)`
- `GetTrip(tripId)`
- `GetRoute(tripId)`
- `AddRouteCheckpoint(request)`

### `BookingApplicationService`
Сценарии:
- `CreateBooking(request)`
- `FindActiveBooking(userId)`
- `CancelBooking(request)`
- `GetBookings()`
- `ExpireExpiredBookings(now)`

### `DriverProfilesApplicationService`
Сценарии:
- `GetProfiles()`
- `GetProfile(profileId)`
- `CreateProfile(request)`
- `UpdateProfile(profileId, request)`
- `VerifyProfile(profileId)`
- `RejectProfile(profileId, request)`

### `PaymentsApplicationService`
Сценарии:
- `GetPayments()`
- `GetPayment(paymentId)`

### `WalletApplicationService`
Сценарии:
- `GetProfile(userId)`
- `TopUp(request)`

### `CrmApplicationService`
Сценарии:
- `GetDashboard()`
- `GetUsers()`
- `GetCars()`
- `GetTrips()`
- `GetPricing()`
- `UpdatePricing(request)`
- `UpdateCarStatus(request)`

## 3. API контроллеры

Public:
- `PublicAuthController`
- `PublicBookingsController`
- `PublicCarsController`
- `PublicRentalsController`
- `PublicTripsController`
- `PublicWalletController`

CRM:
- `CrmDashboardController`
- `CrmUsersController`
- `CrmCarsController`
- `CrmBookingsController`
- `CrmTripsController`
- `CrmPaymentsController`
- `CrmDriverProfilesController`
- `CrmPricingController`

## 4. Демонстрационное хранилище

Текущее состояние: PostgreSQL repositories поверх схемы из `database/01_schema.sql`.

Содержит:
- `Users`
- `DriverProfiles`
- `Cars`
- `Bookings`
- `Trips`
- `Payments`
- `PricingPolicy`

Данные сидируются PostgreSQL-контейнером из `database/02_demo_data.sql`; демонстрационный SQL-сценарий находится в `database/03_demo_scenario.sql`.

## 5. Рекомендуемая реляционная схема БД (production)

```sql
-- users
id UUID PK
full_name VARCHAR(120)
phone_number VARCHAR(20) UNIQUE
status SMALLINT
balance DECIMAL(12,2)
active_trip_id UUID NULL
created_at TIMESTAMP
updated_at TIMESTAMP

-- driver_profiles
id UUID PK
user_id UUID UNIQUE FK users(id)
license_number VARCHAR(40) UNIQUE
license_issued_at DATE
license_expires_at DATE
status SMALLINT
verified_at TIMESTAMP NULL
rejection_reason TEXT NULL
created_at TIMESTAMP
updated_at TIMESTAMP

-- cars
id UUID PK
brand VARCHAR(80)
model VARCHAR(80)
plate_number VARCHAR(20) UNIQUE
accent_color VARCHAR(16)
battery_percent INT
status SMALLINT
latitude DOUBLE PRECISION
longitude DOUBLE PRECISION
assigned_user_id UUID NULL
assigned_trip_id UUID NULL
created_at TIMESTAMP
updated_at TIMESTAMP

-- bookings
id UUID PK
user_id UUID FK users(id)
car_id UUID FK cars(id)
status SMALLINT
created_at TIMESTAMP
expires_at TIMESTAMP
confirmed_at TIMESTAMP NULL
cancelled_at TIMESTAMP NULL
updated_at TIMESTAMP

-- pricing_policies
id UUID PK
unlock_fee DECIMAL(10,2)
minute_fee DECIMAL(10,2)
kilometer_fee DECIMAL(10,2)
updated_at TIMESTAMP

-- trips
id UUID PK
booking_id UUID UNIQUE FK bookings(id)
user_id UUID FK users(id)
car_id UUID FK cars(id)
status SMALLINT
started_at TIMESTAMP
completed_at TIMESTAMP NULL
total_price DECIMAL(12,2)
total_distance_km DOUBLE PRECISION
created_at TIMESTAMP
updated_at TIMESTAMP

-- trip_checkpoints
id UUID PK
trip_id UUID FK trips(id)
latitude DOUBLE PRECISION
longitude DOUBLE PRECISION
timestamp_utc TIMESTAMP
sequence_index INT

-- payments
id UUID PK
trip_id UUID UNIQUE FK trips(id)
user_id UUID FK users(id)
amount DECIMAL(12,2)
status SMALLINT
payment_method VARCHAR(40)
provider_reference VARCHAR(120) NULL
created_at TIMESTAMP
captured_at TIMESTAMP NULL
```

Связи:
- `users (1) -> (N) trips`
- `users (1) -> (1) driver_profiles`
- `users (1) -> (N) bookings`
- `cars (1) -> (N) trips`
- `cars (1) -> (N) bookings`
- `bookings (1) -> (0..1) trips`
- `trips (1) -> (N) trip_checkpoints`
- `trips (1) -> (0..1) payments`
