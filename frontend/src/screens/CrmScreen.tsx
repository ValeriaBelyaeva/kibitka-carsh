import { useMemo, useState } from "react";
import type { FormEvent } from "react";
import type {
  CrmBooking,
  CrmCar,
  CrmDashboard,
  CrmDriverProfile,
  CrmPayment,
  CrmPricing,
  CrmTrip,
  CrmUser,
} from "../types/contracts";

type CrmTab = "summary" | "cars" | "bookings" | "trips" | "payments" | "users" | "profiles" | "pricing";

interface CrmScreenProps {
  dashboard: CrmDashboard | null;
  users: CrmUser[];
  cars: CrmCar[];
  trips: CrmTrip[];
  driverProfiles: CrmDriverProfile[];
  bookings: CrmBooking[];
  payments: CrmPayment[];
  pricing: CrmPricing | null;
  isBusy: boolean;
  onRefresh: () => Promise<void>;
  onUpdatePricing: (unlockFee: number, minuteFee: number, kilometerFee: number) => Promise<void>;
  onToggleCarStatus: (car: CrmCar, status: "Available" | "Maintenance") => Promise<void>;
}

export function CrmScreen({
  dashboard,
  users,
  cars,
  trips,
  driverProfiles,
  bookings,
  payments,
  pricing,
  isBusy,
  onRefresh,
  onUpdatePricing,
  onToggleCarStatus,
}: CrmScreenProps) {
  const [activeTab, setActiveTab] = useState<CrmTab>("summary");
  const [unlockFee, setUnlockFee] = useState(pricing?.unlockFee ?? 79);
  const [minuteFee, setMinuteFee] = useState(pricing?.minuteFee ?? 12);
  const [kilometerFee, setKilometerFee] = useState(pricing?.kilometerFee ?? 18);

  const activeTrips = useMemo(() => trips.filter((trip) => trip.status === "InProgress"), [trips]);
  const activeBookings = useMemo(() => bookings.filter((booking) => booking.status === "Active"), [bookings]);

  async function handlePricingSubmit(event: FormEvent) {
    event.preventDefault();
    await onUpdatePricing(unlockFee, minuteFee, kilometerFee);
  }

  return (
    <section className="screen-content mobile-content-gap">
      <div className="panel">
        <div className="panel-header">
          <h2>CRM</h2>
          <button type="button" className="ghost-button" onClick={onRefresh} disabled={isBusy}>
            Обновить
          </button>
        </div>

        <div className="crm-tabs">
          <button
            type="button"
            className={activeTab === "summary" ? "crm-tab crm-tab_active" : "crm-tab"}
            onClick={() => setActiveTab("summary")}
          >
            Сводка
          </button>
          <button
            type="button"
            className={activeTab === "cars" ? "crm-tab crm-tab_active" : "crm-tab"}
            onClick={() => setActiveTab("cars")}
          >
            Авто
          </button>
          <button
            type="button"
            className={activeTab === "trips" ? "crm-tab crm-tab_active" : "crm-tab"}
            onClick={() => setActiveTab("trips")}
          >
            Поездки
          </button>
          <button
            type="button"
            className={activeTab === "bookings" ? "crm-tab crm-tab_active" : "crm-tab"}
            onClick={() => setActiveTab("bookings")}
          >
            Брони
          </button>
          <button
            type="button"
            className={activeTab === "payments" ? "crm-tab crm-tab_active" : "crm-tab"}
            onClick={() => setActiveTab("payments")}
          >
            Платежи
          </button>
          <button
            type="button"
            className={activeTab === "users" ? "crm-tab crm-tab_active" : "crm-tab"}
            onClick={() => setActiveTab("users")}
          >
            Пользователи
          </button>
          <button
            type="button"
            className={activeTab === "profiles" ? "crm-tab crm-tab_active" : "crm-tab"}
            onClick={() => setActiveTab("profiles")}
          >
            Водители
          </button>
          <button
            type="button"
            className={activeTab === "pricing" ? "crm-tab crm-tab_active" : "crm-tab"}
            onClick={() => setActiveTab("pricing")}
          >
            Тарифы
          </button>
        </div>
      </div>

      {activeTab === "summary" ? (
        <div className="panel">
          {dashboard ? (
            <div className="metrics-grid metrics-grid_summary">
              <div className="metric-card">
                <span>Пользователи</span>
                <b>{dashboard.usersCount}</b>
              </div>
              <div className="metric-card">
                <span>Машины</span>
                <b>{dashboard.carsCount}</b>
              </div>
              <div className="metric-card">
                <span>Активные поездки</span>
                <b>{dashboard.activeTripsCount}</b>
              </div>
              <div className="metric-card">
                <span>Активные брони</span>
                <b>{activeBookings.length}</b>
              </div>
              <div className="metric-card">
                <span>Платежи</span>
                <b>{payments.length}</b>
              </div>
              <div className="metric-card">
                <span>Выручка</span>
                <b>{dashboard.revenueTotal.toFixed(2)} ₽</b>
              </div>
              <div className="metric-card">
                <span>Средний чек</span>
                <b>{dashboard.averageTripPrice.toFixed(2)} ₽</b>
              </div>
              <div className="metric-card">
                <span>Обновлено</span>
                <b>{new Date(dashboard.pricingUpdatedAtUtc).toLocaleString()}</b>
              </div>
            </div>
          ) : (
            <div>Нет данных dashboard.</div>
          )}
        </div>
      ) : null}

      {activeTab === "cars" ? (
        <div className="panel">
          <h3 className="section-title">Автопарк</h3>
          <div className="cars-list">
            {cars.map((car) => (
              <article key={car.id} className="car-card crm-car-card">
                <div className="car-card__left">
                  <div className="car-accent" style={{ backgroundColor: car.accentColor }} />
                  <div>
                    <b>
                      {car.brand} {car.model}
                    </b>
                    <div>{car.plateNumber}</div>
                    <small>
                      {car.status} • {car.batteryPercent}%
                    </small>
                  </div>
                </div>

                <div className="car-card__actions">
                  {car.status !== "Available" ? (
                    <button
                      type="button"
                      className="ghost-button"
                      disabled={isBusy}
                      onClick={() => onToggleCarStatus(car, "Available")}
                    >
                      Вернуть в доступные
                    </button>
                  ) : (
                    <button
                      type="button"
                      className="ghost-button"
                      disabled={isBusy}
                      onClick={() => onToggleCarStatus(car, "Maintenance")}
                    >
                      В техобслуживание
                    </button>
                  )}
                </div>
              </article>
            ))}
          </div>
        </div>
      ) : null}

      {activeTab === "bookings" ? (
        <div className="panel">
          <h3 className="section-title">Бронирования</h3>

          <div className="metrics-grid metrics-grid_trip-summary">
            <div className="metric-card">
              <span>Активных</span>
              <b>{activeBookings.length}</b>
            </div>
            <div className="metric-card">
              <span>Всего</span>
              <b>{bookings.length}</b>
            </div>
          </div>

          <div className="table-wrapper">
            <table>
              <thead>
                <tr>
                  <th>ID</th>
                  <th>Статус</th>
                  <th>Пользователь</th>
                  <th>Авто</th>
                  <th>Истекает</th>
                </tr>
              </thead>
              <tbody>
                {bookings.map((booking) => (
                  <tr key={booking.id}>
                    <td>{booking.id.slice(0, 8)}</td>
                    <td>{booking.status}</td>
                    <td>{booking.userId.slice(0, 8)}</td>
                    <td>{booking.carId.slice(0, 8)}</td>
                    <td>{new Date(booking.expiresAtUtc).toLocaleTimeString()}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      ) : null}

      {activeTab === "trips" ? (
        <div className="panel">
          <h3 className="section-title">Поездки</h3>

          <div className="metrics-grid metrics-grid_trip-summary">
            <div className="metric-card">
              <span>Активных</span>
              <b>{activeTrips.length}</b>
            </div>
            <div className="metric-card">
              <span>Всего</span>
              <b>{trips.length}</b>
            </div>
          </div>

          <div className="table-wrapper">
            <table>
              <thead>
                <tr>
                  <th>ID</th>
                  <th>Статус</th>
                  <th>Путь</th>
                  <th>Цена</th>
                </tr>
              </thead>
              <tbody>
                {trips.map((trip) => (
                  <tr key={trip.id}>
                    <td>{trip.id.slice(0, 8)}</td>
                    <td>{trip.status}</td>
                    <td>{trip.totalDistanceKilometers.toFixed(2)} км</td>
                    <td>{trip.totalPrice.toFixed(2)} ₽</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      ) : null}

      {activeTab === "payments" ? (
        <div className="panel">
          <h3 className="section-title">Платежи</h3>
          <div className="table-wrapper">
            <table>
              <thead>
                <tr>
                  <th>ID</th>
                  <th>Trip</th>
                  <th>Статус</th>
                  <th>Метод</th>
                  <th>Сумма</th>
                </tr>
              </thead>
              <tbody>
                {payments.map((payment) => (
                  <tr key={payment.id}>
                    <td>{payment.id.slice(0, 8)}</td>
                    <td>{payment.tripId.slice(0, 8)}</td>
                    <td>{payment.status}</td>
                    <td>{payment.paymentMethod}</td>
                    <td>{payment.amount.toFixed(2)} ₽</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      ) : null}

      {activeTab === "users" ? (
        <div className="panel">
          <h3 className="section-title">Пользователи</h3>
          <div className="table-wrapper">
            <table>
              <thead>
                <tr>
                  <th>Имя</th>
                  <th>Телефон</th>
                  <th>Баланс</th>
                  <th>Статус</th>
                </tr>
              </thead>
              <tbody>
                {users.map((user) => (
                  <tr key={user.id}>
                    <td>{user.fullName}</td>
                    <td>{user.phoneNumber}</td>
                    <td>{user.balance.toFixed(2)} ₽</td>
                    <td>{user.status}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      ) : null}

      {activeTab === "profiles" ? (
        <div className="panel">
          <h3 className="section-title">Водительские профили</h3>
          <div className="table-wrapper">
            <table>
              <thead>
                <tr>
                  <th>ID</th>
                  <th>Пользователь</th>
                  <th>ВУ</th>
                  <th>Действует до</th>
                  <th>Статус</th>
                </tr>
              </thead>
              <tbody>
                {driverProfiles.map((profile) => (
                  <tr key={profile.id}>
                    <td>{profile.id.slice(0, 8)}</td>
                    <td>{profile.userId.slice(0, 8)}</td>
                    <td>{profile.licenseNumber}</td>
                    <td>{new Date(profile.licenseExpiresAt).toLocaleDateString()}</td>
                    <td>{profile.status}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </div>
      ) : null}

      {activeTab === "pricing" ? (
        <div className="panel">
          <h3 className="section-title">Тарифы</h3>

          <form className="pricing-form" onSubmit={handlePricingSubmit}>
            <label>
              Unlock
              <input
                type="number"
                value={unlockFee}
                onChange={(event) => setUnlockFee(Number(event.target.value))}
                min={0}
                step={1}
              />
            </label>
            <label>
              Минута
              <input
                type="number"
                value={minuteFee}
                onChange={(event) => setMinuteFee(Number(event.target.value))}
                min={0}
                step={1}
              />
            </label>
            <label>
              Километр
              <input
                type="number"
                value={kilometerFee}
                onChange={(event) => setKilometerFee(Number(event.target.value))}
                min={0}
                step={1}
              />
            </label>
            <button type="submit" className="primary-button" disabled={isBusy}>
              Сохранить
            </button>
          </form>

          {pricing ? <small>Обновлено: {new Date(pricing.updatedAtUtc).toLocaleString()}</small> : null}
        </div>
      ) : null}
    </section>
  );
}
