import { useEffect, useState } from "react";
import { KibitkaMap } from "../components/KibitkaMap";
import { getCarPlaceholderImage } from "../constants/carMedia";
import { getCarCatalogItem } from "../constants/carCatalog";
import type { MapPoint } from "../constants/demoRoutes";
import type { BookingView, CarCard, PricingView, TripView } from "../types/contracts";

type DriveTariff = "base" | "fix";

interface MapScreenProps {
  cars: CarCard[];
  selectedCarId: string | null;
  activeBooking: BookingView | null;
  activeTrip: TripView | null;
  pricing: PricingView;
  isBusy: boolean;
  plannedRoutePoints: MapPoint[];
  movingPoint: MapPoint | null;
  selectedCarRemainingDistanceKilometers: number;
  selectedCarDirectionLabel: string;
  onSelectCar: (carId: string | null) => void;
  onCreateBooking: (carId: string) => Promise<void>;
  onCancelBooking: () => Promise<void>;
  onStartRental: (carId: string) => Promise<void>;
  onFinishRental: () => Promise<void>;
}

export function MapScreen({
  cars,
  selectedCarId,
  activeBooking,
  activeTrip,
  pricing,
  isBusy,
  plannedRoutePoints,
  movingPoint,
  selectedCarRemainingDistanceKilometers,
  selectedCarDirectionLabel,
  onSelectCar,
  onCreateBooking,
  onCancelBooking,
  onStartRental,
  onFinishRental,
}: MapScreenProps) {
  const [isSheetExpanded, setIsSheetExpanded] = useState(false);
  const [selectedTariff, setSelectedTariff] = useState<DriveTariff>("base");
  const [serviceNotice, setServiceNotice] = useState<string | null>(null);

  const selectedCar = cars.find((car) => car.id === selectedCarId) ?? null;
  const travelledRoutePoints = activeTrip?.routePoints ?? [];
  const selectedCarBooking = selectedCar && activeBooking?.carId === selectedCar.id ? activeBooking : null;
  const selectedCarCatalogItem = selectedCar ? getCarCatalogItem(selectedCar.id) : null;

  const estimatedMinutes = Math.max(1, Math.round(selectedCarRemainingDistanceKilometers * 2.2));
  const estimatedPrice = pricing.unlockFee
    + (pricing.minuteFee * estimatedMinutes)
    + (pricing.kilometerFee * selectedCarRemainingDistanceKilometers);
  const waitingRate = Math.max(1, Math.round(pricing.minuteFee * 0.3));
  const bookingTtlSeconds = Math.max(0, selectedCarBooking?.remainingTtlSeconds ?? 0);
  const bookingTtlLabel = `${Math.floor(bookingTtlSeconds / 60)}:${String(bookingTtlSeconds % 60).padStart(2, "0")}`;
  const selectedTariffLabel = selectedTariff === "base" ? "Базовый" : "Drive Fix";

  useEffect(() => {
    if (!serviceNotice) {
      return undefined;
    }

    const timeoutId = window.setTimeout(() => setServiceNotice(null), 2600);

    return () => window.clearTimeout(timeoutId);
  }, [serviceNotice]);

  function handleBackClick() {
    if (isSheetExpanded) {
      setIsSheetExpanded(false);
      return;
    }

    onSelectCar(null);
  }

  async function handleBookingClick(car: CarCard) {
    if (car.status !== "Available") {
      setServiceNotice("Эта машина сейчас недоступна. Выберите другую на карте.");
      return;
    }

    await onCreateBooking(car.id);
  }

  function handleServiceAction(label: string) {
    setServiceNotice(`${label}: демо-действие открыто. В production здесь будет отдельный экран.`);
  }

  function handleCarSelect(carId: string) {
    setIsSheetExpanded(false);
    setServiceNotice(null);
    onSelectCar(carId);
  }

  return (
    <section className="map-screen-mobile">
      <div className="map-mobile-shell">
        <KibitkaMap
          cars={cars}
          selectedCarId={selectedCarId}
          travelledRoutePoints={travelledRoutePoints}
          plannedRoutePoints={plannedRoutePoints}
          movingPoint={movingPoint}
          onSelectCar={handleCarSelect}
        />

        <div className="map-mobile-toolbar">
          <button type="button" className="map-round-button" aria-label="Назад" onClick={handleBackClick}>
            ‹
          </button>
          <span className="map-mobile-toolbar__city">Санкт-Петербург</span>
          <span className="map-mobile-toolbar__mode">{activeTrip ? "В пути" : "Машины рядом"}</span>
        </div>

        {selectedCar ? (
          <div
            className={[
              "car-bottom-sheet",
              activeTrip ? "car-bottom-sheet_trip" : "",
              isSheetExpanded ? "car-bottom-sheet_expanded" : "car-bottom-sheet_compact",
            ].filter(Boolean).join(" ")}
          >
            <button
              type="button"
              className="sheet-grabber-button"
              aria-expanded={isSheetExpanded}
              onClick={() => setIsSheetExpanded((value) => !value)}
            >
              <span aria-hidden />
              {isSheetExpanded ? "Свернуть" : "Подробнее"}
            </button>

            {activeTrip ? (
              <div className="drive-trip-card">
                <div className="drive-trip-card__price">
                  <span>Поездка</span>
                  <strong>{Math.max(0, Math.round(activeTrip.totalPrice))} ₽</strong>
                  <small>{activeTrip.routePoints.length || 1} точек</small>
                </div>

                <div className="drive-trip-car">
                  <div>
                    <b>{selectedCar.displayName}</b>
                    <span>
                      {selectedCar.plateNumber} · {selectedCar.batteryPercent}%
                    </span>
                  </div>
                  <img
                    src={getCarPlaceholderImage(selectedCar.id)}
                    alt={`Автомобиль ${selectedCar.displayName}`}
                  />
                </div>

                <div className="drive-action-grid">
                  <button type="button" className="drive-action" onClick={() => handleServiceAction("Зона парковок")}>
                    Зона парковок
                  </button>
                  <button type="button" className="drive-action" onClick={() => handleServiceAction("Акт")}>
                    Акт
                  </button>
                  <button
                    type="button"
                    className="drive-action drive-action_wide"
                    onClick={() => handleServiceAction("Фото повреждения")}
                  >
                    Фото повреждения
                  </button>
                </div>

                {serviceNotice ? <div className="drive-inline-notice" aria-live="polite">{serviceNotice}</div> : null}

                <button
                  type="button"
                  className="danger-button car-bottom-sheet__action"
                  disabled={isBusy}
                  onClick={onFinishRental}
                >
                  Завершить поездку
                </button>
              </div>
            ) : (
              <>
                <div className="drive-price-banner">
                  <span>Примерно до машины</span>
                  <strong>{Math.round(estimatedPrice)} ₽</strong>
                  <small>У вас будет {Math.max(10, estimatedMinutes)} мин, чтобы дойти до машины</small>
                </div>

                <div className="drive-car-hero">
                  <div className="drive-car-hero__title">
                    <div>
                      <b>{selectedCar.displayName}</b>
                      <span>
                        {selectedCar.plateNumber} · {selectedCarCatalogItem?.classLabel}
                      </span>
                    </div>
                    <span className="drive-plate">{selectedCar.status}</span>
                  </div>
                  <img
                    className="drive-car-image"
                    src={getCarPlaceholderImage(selectedCar.id)}
                    alt={`Автомобиль ${selectedCar.displayName}`}
                  />
                </div>

                <div className="drive-feature-tags">
                  <span>Бак {selectedCar.batteryPercent}%</span>
                  <span>Удаленное охлаждение</span>
                  <span>Бортовой компьютер</span>
                </div>

                <div className="drive-selected-row">
                  <div>
                    <span>Выбран тариф</span>
                    <b>{selectedTariffLabel}</b>
                  </div>
                  <button type="button" className="ghost-button" onClick={() => setIsSheetExpanded((value) => !value)}>
                    {isSheetExpanded ? "Скрыть тарифы" : "Выбрать тариф"}
                  </button>
                </div>

                {isSheetExpanded ? (
                  <div className="drive-details">
                    <div className="drive-tariffs">
                      <button
                        type="button"
                        className={
                          selectedTariff === "base"
                            ? "drive-tariff-card drive-tariff-card_base drive-tariff-card_selected"
                            : "drive-tariff-card drive-tariff-card_base"
                        }
                        aria-pressed={selectedTariff === "base"}
                        onClick={() => setSelectedTariff("base")}
                      >
                        <h4>Базовый</h4>
                        <div>
                          <span>В пути</span>
                          <b>{pricing.minuteFee.toFixed(0)}</b>
                          <small>₽/мин</small>
                        </div>
                        <div>
                          <span>Ожидание</span>
                          <b>{waitingRate}</b>
                          <small>₽/мин</small>
                        </div>
                      </button>

                      <button
                        type="button"
                        className={
                          selectedTariff === "fix"
                            ? "drive-tariff-card drive-tariff-card_fix drive-tariff-card_selected"
                            : "drive-tariff-card drive-tariff-card_fix"
                        }
                        aria-pressed={selectedTariff === "fix"}
                        onClick={() => setSelectedTariff("fix")}
                      >
                        <h4>Drive Fix</h4>
                        <p>Маршрут {selectedCarDirectionLabel.toLowerCase()}, цена от {Math.round(estimatedPrice)} ₽</p>
                        <small>{selectedCarRemainingDistanceKilometers.toFixed(1)} км до цели</small>
                      </button>
                    </div>

                    <div className="drive-action-grid drive-action-grid_pretrip">
                      <button type="button" className="drive-action" onClick={() => handleServiceAction("Сигнал")}>
                        Посигналить
                      </button>
                      <button type="button" className="drive-action" onClick={() => handleServiceAction("Прогреть")}>
                        Прогреть
                      </button>
                      <button
                        type="button"
                        className="drive-action drive-action_wide"
                        onClick={() => handleServiceAction("Поддержка")}
                      >
                        Служба поддержки
                      </button>
                    </div>
                  </div>
                ) : null}

                {serviceNotice ? <div className="drive-inline-notice" aria-live="polite">{serviceNotice}</div> : null}

                <div className="drive-sticky-actions">
                  {!selectedCarBooking ? (
                    <button
                      type="button"
                      className="primary-button car-bottom-sheet__action"
                      disabled={isBusy}
                      onClick={() => handleBookingClick(selectedCar)}
                    >
                      {selectedCar.status === "Available" ? "Забронировать" : "Выбрать другую машину"}
                    </button>
                  ) : (
                    <div className="booking-actions">
                      <div className="booking-actions__status">
                        <b>Машина забронирована</b>
                        <span>Осталось {bookingTtlLabel}</span>
                      </div>
                      <button
                        type="button"
                        className="primary-button"
                        disabled={isBusy}
                        onClick={() => onStartRental(selectedCar.id)}
                      >
                        Открыть и начать поездку
                      </button>
                      <button
                        type="button"
                        className="ghost-button"
                        disabled={isBusy}
                        onClick={onCancelBooking}
                      >
                        Отменить бронь
                      </button>
                    </div>
                  )}
                </div>
              </>
            )}
          </div>
        ) : null}
      </div>

      {!selectedCar ? (
        <div className="cars-carousel">
          {cars.map((car) => (
            <button
              key={car.id}
              type="button"
              className="car-pill"
              onClick={() => handleCarSelect(car.id)}
            >
              <div className="car-pill__title">{car.displayName}</div>
              <small>
                {car.plateNumber} • {car.batteryPercent}%
              </small>
            </button>
          ))}
        </div>
      ) : null}
    </section>
  );
}
