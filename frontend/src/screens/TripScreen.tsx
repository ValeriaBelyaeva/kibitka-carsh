import type { TripView } from "../types/contracts";

interface TripScreenProps {
  activeTrip: TripView | null;
  isBusy: boolean;
  onForceRefresh: () => Promise<void>;
}

export function TripScreen({ activeTrip, isBusy, onForceRefresh }: TripScreenProps) {
  if (!activeTrip) {
    return (
      <section className="screen-content mobile-content-gap">
        <div className="panel empty-state">Нет активной поездки. Выберите машину на карте и запустите аренду.</div>
      </section>
    );
  }

  return (
    <section className="screen-content mobile-content-gap">
      <div className="panel">
        <div className="panel-header">
          <h2>Активная поездка</h2>
          <span className="status-chip">{activeTrip.status}</span>
        </div>

        <div className="metrics-grid metrics-grid_trip">
          <div className="metric-card">
            <span>Trip ID</span>
            <b>{activeTrip.id.slice(0, 8)}</b>
          </div>
          <div className="metric-card">
            <span>Точек маршрута</span>
            <b>{activeTrip.routePoints.length}</b>
          </div>
          <div className="metric-card">
            <span>Дистанция</span>
            <b>{activeTrip.totalDistanceKilometers.toFixed(2)} км</b>
          </div>
          <div className="metric-card">
            <span>Чек</span>
            <b>{activeTrip.totalPrice.toFixed(2)} ₽</b>
          </div>
        </div>

        <button type="button" className="ghost-button" onClick={onForceRefresh} disabled={isBusy}>
          Обновить статус поездки
        </button>
      </div>

      <div className="panel">
        <h3 className="section-title">История точек</h3>
        <ol className="timeline">
          {activeTrip.routePoints.map((point, index) => (
            <li key={`${point.timestampUtc}-${index}`}>
              <span>
                {point.latitude.toFixed(5)}, {point.longitude.toFixed(5)}
              </span>
              <small>{new Date(point.timestampUtc).toLocaleTimeString()}</small>
            </li>
          ))}
        </ol>
      </div>
    </section>
  );
}
