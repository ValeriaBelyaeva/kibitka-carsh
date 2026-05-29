import { useCallback, useEffect, useMemo, useRef, useState } from "react";
import axios from "axios";
import { AuthScreen } from "./screens/AuthScreen";
import { MapScreen } from "./screens/MapScreen";
import { TripScreen } from "./screens/TripScreen";
import { WalletScreen } from "./screens/WalletScreen";
import { CrmScreen } from "./screens/CrmScreen";
import { BottomNav, type AppScreen } from "./components/BottomNav";
import { ThemeToggle } from "./components/ThemeToggle";
import { useTelegram } from "./hooks/useTelegram";
import {
  addTripCheckpoint,
  cancelBooking,
  createBooking,
  finishRental,
  getActiveBooking,
  getActiveTrip,
  getCars,
  login,
  loginDemoAccount,
  startRental,
  topUpWallet,
} from "./services/publicApi";
import {
  getCrmBookings,
  getCrmCars,
  getCrmDashboard,
  getCrmDriverProfiles,
  getCrmPayments,
  getCrmPricing,
  getCrmTrips,
  getCrmUsers,
  updateCrmCarStatus,
  updateCrmPricing,
} from "./services/crmApi";
import {
  calculateNearestRouteRuntimeState,
  estimateDistanceKilometers,
  getActiveRoutePoints,
  getDemoRouteForCar,
  type CarRouteRuntimeState,
  type RouteDirection,
} from "./constants/demoRoutes";
import type {
  ApiError,
  AuthSession,
  BookingView,
  CarCard,
  CrmBooking,
  CrmCar,
  CrmDashboard,
  CrmDriverProfile,
  CrmPayment,
  CrmPricing,
  CrmTrip,
  CrmUser,
  TripView,
} from "./types/contracts";
import "./App.css";

const routeStorageKey = "kibitka-route-runtime-v2";

function App() {
  const telegramContext = useTelegram();

  const [theme, setTheme] = useState<"light" | "dark">(() => {
    const storedTheme = localStorage.getItem("kibitka-theme");

    if (storedTheme === "light" || storedTheme === "dark") {
      return storedTheme;
    }

    return telegramContext.colorScheme === "dark" ? "dark" : "light";
  });

  const [screen, setScreen] = useState<AppScreen>("map");
  const [session, setSession] = useState<AuthSession | null>(null);
  const [cars, setCars] = useState<CarCard[]>([]);
  const [activeBooking, setActiveBooking] = useState<BookingView | null>(null);
  const [activeTrip, setActiveTrip] = useState<TripView | null>(null);
  const [selectedCarId, setSelectedCarId] = useState<string | null>(null);
  const [routeRuntimeStateByCarId, setRouteRuntimeStateByCarId] = useState<Record<string, CarRouteRuntimeState>>(loadRouteRuntimeFromStorage);

  const [crmDashboard, setCrmDashboard] = useState<CrmDashboard | null>(null);
  const [crmUsers, setCrmUsers] = useState<CrmUser[]>([]);
  const [crmCars, setCrmCars] = useState<CrmCar[]>([]);
  const [crmTrips, setCrmTrips] = useState<CrmTrip[]>([]);
  const [crmDriverProfiles, setCrmDriverProfiles] = useState<CrmDriverProfile[]>([]);
  const [crmBookings, setCrmBookings] = useState<CrmBooking[]>([]);
  const [crmPayments, setCrmPayments] = useState<CrmPayment[]>([]);
  const [crmPricing, setCrmPricing] = useState<CrmPricing | null>(null);

  const [isBusy, setIsBusy] = useState(false);
  const [errorMessage, setErrorMessage] = useState("");

  const autoDriveInProgressRef = useRef(false);

  const pricing = useMemo(() => {
    return session?.pricing ?? { unlockFee: 79, minuteFee: 12, kilometerFee: 18, hourFee: 720 };
  }, [session]);

  const selectedCar = useMemo(() => {
    if (!selectedCarId) {
      return null;
    }

    return cars.find((car) => car.id === selectedCarId) ?? null;
  }, [cars, selectedCarId]);

  const selectedCarRouteState = useMemo(() => {
    if (!selectedCar) {
      return null;
    }

    return getCarRouteRuntimeState(routeRuntimeStateByCarId, selectedCar);
  }, [routeRuntimeStateByCarId, selectedCar]);

  const selectedCarDirectionLabel = useMemo(() => {
    if (!selectedCarRouteState) {
      return "A → B";
    }

    return selectedCarRouteState.direction === "toPointB" ? "A → B" : "B → A";
  }, [selectedCarRouteState]);

  const plannedRoutePoints = useMemo(() => {
    if (!selectedCar || !selectedCarRouteState) {
      return [];
    }

    const route = getDemoRouteForCar(selectedCar.id);
    const activeRoutePoints = getActiveRoutePoints(route, selectedCarRouteState.direction);
    const clampedIndex = clampIndex(selectedCarRouteState.index, activeRoutePoints.length);

    return activeRoutePoints.slice(clampedIndex);
  }, [selectedCar, selectedCarRouteState]);

  const selectedCarRemainingDistanceKilometers = useMemo(() => estimateDistanceKilometers(plannedRoutePoints), [plannedRoutePoints]);

  const movingPoint = useMemo(() => {
    if (activeTrip && activeTrip.routePoints.length > 0) {
      const lastRoutePoint = activeTrip.routePoints[activeTrip.routePoints.length - 1];

      return {
        latitude: lastRoutePoint.latitude,
        longitude: lastRoutePoint.longitude,
      };
    }

    if (!selectedCar) {
      return null;
    }

    return {
      latitude: selectedCar.latitude,
      longitude: selectedCar.longitude,
    };
  }, [activeTrip, selectedCar]);

  useEffect(() => {
    document.documentElement.dataset.theme = theme;
    localStorage.setItem("kibitka-theme", theme);
  }, [theme]);

  useEffect(() => {
    localStorage.setItem(routeStorageKey, JSON.stringify(routeRuntimeStateByCarId));
  }, [routeRuntimeStateByCarId]);

  async function loadPublicData(userId: string) {
    const [loadedCars, loadedActiveTrip, loadedActiveBooking] = await Promise.all([
      getCars(true),
      getActiveTrip(userId),
      getActiveBooking(userId),
    ]);

    setCars(loadedCars);
    setActiveTrip(loadedActiveTrip);
    setActiveBooking(loadedActiveBooking);
    setRouteRuntimeStateByCarId((state) => syncRouteRuntimeState(state, loadedCars));

    if (loadedActiveTrip) {
      setSelectedCarId(loadedActiveTrip.carId);
    } else if (loadedActiveBooking) {
      setSelectedCarId(loadedActiveBooking.carId);
    } else if (loadedCars.length > 0 && !selectedCarId) {
      setSelectedCarId(loadedCars[0].id);
    }
  }

  async function loadCrmData() {
    const [
      dashboard,
      users,
      carsResponse,
      tripsResponse,
      driverProfilesResponse,
      bookingsResponse,
      paymentsResponse,
      pricingResponse,
    ] = await Promise.all([
      getCrmDashboard(),
      getCrmUsers(),
      getCrmCars(),
      getCrmTrips(),
      getCrmDriverProfiles(),
      getCrmBookings(),
      getCrmPayments(),
      getCrmPricing(),
    ]);

    setCrmDashboard(dashboard);
    setCrmUsers(users);
    setCrmCars(carsResponse);
    setCrmTrips(tripsResponse);
    setCrmDriverProfiles(driverProfilesResponse);
    setCrmBookings(bookingsResponse);
    setCrmPayments(paymentsResponse);
    setCrmPricing(pricingResponse);
  }

  function clearError() {
    setErrorMessage("");
  }

  function setErrorFromUnknown(error: unknown) {
    if (axios.isAxiosError(error)) {
      const apiError = error.response?.data as ApiError | undefined;
      setErrorMessage(apiError?.message ?? error.message);
      return;
    }

    setErrorMessage("Произошла неизвестная ошибка.");
  }

  async function withBusyState(action: () => Promise<void>) {
    setIsBusy(true);
    clearError();

    try {
      await action();
    } catch (error) {
      setErrorFromUnknown(error);
    } finally {
      setIsBusy(false);
    }
  }

  async function handleSession(nextSession: AuthSession) {
    setSession(nextSession);
    setActiveTrip(nextSession.activeTrip);

    await loadPublicData(nextSession.user.id);

    if (screen === "crm") {
      await loadCrmData();
    }
  }

  async function handleDemoLogin() {
    await withBusyState(async () => {
      const nextSession = await loginDemoAccount();
      await handleSession(nextSession);
    });
  }

  async function handleLogin(phoneNumber: string, pinCode: string) {
    await withBusyState(async () => {
      const nextSession = await login(phoneNumber, pinCode);
      await handleSession(nextSession);
    });
  }

  async function handleStartRental(carId: string) {
    if (!session) {
      return;
    }

    await withBusyState(async () => {
      const result = await startRental(session.user.id, carId);

      setSession({
        ...session,
        user: result.user,
        activeTrip: result.trip,
      });
      setActiveTrip(result.trip);
      setActiveBooking(null);
      setSelectedCarId(carId);

      await loadPublicData(session.user.id);
    });
  }

  async function handleCreateBooking(carId: string) {
    if (!session) {
      return;
    }

    await withBusyState(async () => {
      const booking = await createBooking(session.user.id, carId);
      setActiveBooking(booking);
      setSelectedCarId(carId);

      await loadPublicData(session.user.id);
    });
  }

  async function handleCancelBooking() {
    if (!session || !activeBooking) {
      return;
    }

    await withBusyState(async () => {
      await cancelBooking(session.user.id, activeBooking.id);
      setActiveBooking(null);

      await loadPublicData(session.user.id);
    });
  }

  async function handleFinishRental() {
    if (!session || !activeTrip) {
      return;
    }

    const car = cars.find((item) => item.id === activeTrip.carId) ?? null;
    const fallbackPoint = activeTrip.routePoints.at(-1);

    const latitude = fallbackPoint?.latitude ?? car?.latitude ?? 59.93863;
    const longitude = fallbackPoint?.longitude ?? car?.longitude ?? 30.31413;
    const batteryPercent = Math.max(8, (car?.batteryPercent ?? 74) - 2);

    await withBusyState(async () => {
      const result = await finishRental(session.user.id, activeTrip.id, batteryPercent, latitude, longitude);

      setSession({
        ...session,
        user: result.user,
        activeTrip: null,
      });
      setActiveTrip(null);
      setActiveBooking(null);

      await loadPublicData(session.user.id);
    });
  }

  async function handleTopUp(amount: number) {
    if (!session) {
      return;
    }

    await withBusyState(async () => {
      const user = await topUpWallet(session.user.id, amount);
      setSession({
        ...session,
        user,
      });
    });
  }

  async function handleOpenCrm() {
    await withBusyState(async () => {
      await loadCrmData();
    });
  }

  async function handleUpdatePricing(unlockFee: number, minuteFee: number, kilometerFee: number) {
    await withBusyState(async () => {
      const updatedPricing = await updateCrmPricing(unlockFee, minuteFee, kilometerFee);
      setCrmPricing(updatedPricing);
      await loadCrmData();
    });
  }

  async function handleToggleCarStatus(car: CrmCar, status: "Available" | "Maintenance") {
    await withBusyState(async () => {
      await updateCrmCarStatus(car.id, status, car.batteryPercent, car.latitude, car.longitude);
      await loadCrmData();

      if (session) {
        await loadPublicData(session.user.id);
      }
    });
  }

  const advanceActiveTripRoute = useCallback(async () => {
    if (autoDriveInProgressRef.current) {
      return;
    }

    if (!session || !activeTrip) {
      return;
    }

    const car = cars.find((item) => item.id === activeTrip.carId);

    if (!car) {
      return;
    }

    const runtimeState = getCarRouteRuntimeState(routeRuntimeStateByCarId, car);
    const route = getDemoRouteForCar(car.id);
    const activeRoutePoints = getActiveRoutePoints(route, runtimeState.direction);

    if (activeRoutePoints.length <= 1) {
      return;
    }

    const currentIndex = clampIndex(runtimeState.index, activeRoutePoints.length);
    const nextIndex = Math.min(currentIndex + 1, activeRoutePoints.length - 1);
    const nextPoint = activeRoutePoints[nextIndex];

    autoDriveInProgressRef.current = true;

    try {
      const updatedTrip = await addTripCheckpoint(
        activeTrip.id,
        nextPoint.latitude,
        nextPoint.longitude,
        new Date().toISOString(),
      );

      setActiveTrip(updatedTrip);
      setSession((state) => (state ? { ...state, activeTrip: updatedTrip } : state));
      setCars((state) => state.map((item) => (item.id === car.id
        ? {
          ...item,
          latitude: nextPoint.latitude,
          longitude: nextPoint.longitude,
          batteryPercent: Math.max(8, item.batteryPercent - 1),
        }
        : item)));

      setRouteRuntimeStateByCarId((state) => {
        const nextState: Record<string, CarRouteRuntimeState> = { ...state };

        if (nextIndex >= activeRoutePoints.length - 1) {
          const nextDirection: RouteDirection = runtimeState.direction === "toPointB" ? "toPointA" : "toPointB";
          nextState[car.id] = {
            direction: nextDirection,
            index: 0,
          };
        } else {
          nextState[car.id] = {
            direction: runtimeState.direction,
            index: nextIndex,
          };
        }

        return nextState;
      });
    } catch (error) {
      setErrorFromUnknown(error);
    } finally {
      autoDriveInProgressRef.current = false;
    }
  }, [activeTrip, cars, routeRuntimeStateByCarId, session]);

  useEffect(() => {
    if (!activeTrip || !session) {
      return;
    }

    const intervalId = window.setInterval(() => {
      void advanceActiveTripRoute();
    }, 2500);

    return () => {
      window.clearInterval(intervalId);
    };
  }, [activeTrip, advanceActiveTripRoute, session]);

  function handleChangeScreen(nextScreen: AppScreen) {
    setScreen(nextScreen);

    if (nextScreen === "crm") {
      void handleOpenCrm();
    }
  }

  function handleLogout() {
    setSession(null);
    setCars([]);
    setActiveBooking(null);
    setActiveTrip(null);
    setSelectedCarId(null);
    setCrmDashboard(null);
    setCrmUsers([]);
    setCrmCars([]);
    setCrmTrips([]);
    setCrmDriverProfiles([]);
    setCrmBookings([]);
    setCrmPayments([]);
    setCrmPricing(null);
    setScreen("map");
    clearError();
  }

  return (
    <main className="app-shell">
      <header className="app-header mobile-header">
        <div className="app-header__left">
          <div className="app-title">Кибитка Драйв</div>
          {session ? <small>{session.user.fullName}</small> : <small>Вход в систему</small>}
        </div>

        <div className="app-header__right">
          <ThemeToggle theme={theme} onToggle={() => setTheme(theme === "light" ? "dark" : "light")} />
          {session ? (
            <button type="button" className="ghost-button" onClick={handleLogout}>
              Выйти
            </button>
          ) : null}
        </div>
      </header>

      {!session ? (
        <AuthScreen
          isLoading={isBusy}
          isTelegram={telegramContext.isTelegram}
          errorMessage={errorMessage}
          onDemoLogin={handleDemoLogin}
          onLogin={handleLogin}
        />
      ) : (
        <>
          {screen === "map" ? (
            <MapScreen
              cars={cars}
              selectedCarId={selectedCarId}
              activeBooking={activeBooking}
              activeTrip={activeTrip}
              pricing={pricing}
              isBusy={isBusy}
              plannedRoutePoints={plannedRoutePoints}
              movingPoint={movingPoint}
              selectedCarRemainingDistanceKilometers={selectedCarRemainingDistanceKilometers}
              selectedCarDirectionLabel={selectedCarDirectionLabel}
              onSelectCar={setSelectedCarId}
              onCreateBooking={handleCreateBooking}
              onCancelBooking={handleCancelBooking}
              onStartRental={handleStartRental}
              onFinishRental={handleFinishRental}
            />
          ) : null}

          {screen === "trip" ? (
            <TripScreen
              activeTrip={activeTrip}
              isBusy={isBusy}
              onForceRefresh={async () => {
                if (!session) {
                  return;
                }

                await loadPublicData(session.user.id);
              }}
            />
          ) : null}

          {screen === "wallet" ? (
            <WalletScreen user={session.user} isBusy={isBusy} onTopUp={handleTopUp} />
          ) : null}

          {screen === "crm" ? (
            <CrmScreen
              dashboard={crmDashboard}
              users={crmUsers}
              cars={crmCars}
              trips={crmTrips}
              driverProfiles={crmDriverProfiles}
              bookings={crmBookings}
              payments={crmPayments}
              pricing={crmPricing}
              isBusy={isBusy}
              onRefresh={handleOpenCrm}
              onUpdatePricing={handleUpdatePricing}
              onToggleCarStatus={handleToggleCarStatus}
            />
          ) : null}

          {errorMessage ? <div className="toast-error">{errorMessage}</div> : null}
          <BottomNav activeScreen={screen} onChangeScreen={handleChangeScreen} />
        </>
      )}
    </main>
  );
}

function loadRouteRuntimeFromStorage(): Record<string, CarRouteRuntimeState> {
  try {
    const raw = localStorage.getItem(routeStorageKey);

    if (!raw) {
      return {};
    }

    const parsed = JSON.parse(raw) as Record<string, CarRouteRuntimeState>;

    return parsed ?? {};
  } catch {
    return {};
  }
}

function syncRouteRuntimeState(
  previousState: Record<string, CarRouteRuntimeState>,
  loadedCars: CarCard[],
): Record<string, CarRouteRuntimeState> {
  const maxPositionMismatchKilometers = 1.2;
  const nextState: Record<string, CarRouteRuntimeState> = { ...previousState };

  for (const car of loadedCars) {
    if (nextState[car.id]) {
      const route = getDemoRouteForCar(car.id);
      const activeRoute = getActiveRoutePoints(route, nextState[car.id].direction);
      const normalizedIndex = clampIndex(nextState[car.id].index, activeRoute.length);
      const trackedPoint = activeRoute[normalizedIndex];
      const positionMismatch = trackedPoint
        ? estimateDistanceKilometers([
          trackedPoint,
          { latitude: car.latitude, longitude: car.longitude },
        ])
        : 0;

      if (positionMismatch > maxPositionMismatchKilometers) {
        nextState[car.id] = calculateNearestRouteRuntimeState(route, {
          latitude: car.latitude,
          longitude: car.longitude,
        });

        continue;
      }

      nextState[car.id] = {
        direction: nextState[car.id].direction,
        index: normalizedIndex,
      };
      continue;
    }

    nextState[car.id] = calculateNearestRouteRuntimeState(getDemoRouteForCar(car.id), {
      latitude: car.latitude,
      longitude: car.longitude,
    });
  }

  return nextState;
}

function getCarRouteRuntimeState(
  state: Record<string, CarRouteRuntimeState>,
  car: CarCard,
): CarRouteRuntimeState {
  const storedState = state[car.id];

  if (storedState) {
    return storedState;
  }

  return calculateNearestRouteRuntimeState(getDemoRouteForCar(car.id), {
    latitude: car.latitude,
    longitude: car.longitude,
  });
}

function clampIndex(index: number, routeLength: number): number {
  if (routeLength <= 0) {
    return 0;
  }

  if (index < 0) {
    return 0;
  }

  if (index >= routeLength) {
    return routeLength - 1;
  }

  return index;
}

export default App;
