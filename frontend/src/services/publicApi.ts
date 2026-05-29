import { httpClient } from "./httpClient";
import type {
  AuthSession,
  BookingView,
  CarCard,
  RentalFinishResult,
  RentalStartResult,
  RoutePoint,
  TripView,
  UserProfile,
} from "../types/contracts";

export async function loginDemoAccount(): Promise<AuthSession> {
  const response = await httpClient.post<AuthSession>("/api/public/auth/demo-login");
  return response.data;
}

export async function login(phoneNumber: string, pinCode: string): Promise<AuthSession> {
  const response = await httpClient.post<AuthSession>("/api/public/auth/login", {
    phoneNumber,
    pinCode,
  });

  return response.data;
}

export async function getCars(includeUnavailable: boolean): Promise<CarCard[]> {
  const response = await httpClient.get<CarCard[]>("/api/public/cars", {
    params: { includeUnavailable },
  });

  return response.data;
}

export async function createBooking(userId: string, carId: string): Promise<BookingView> {
  const response = await httpClient.post<BookingView>("/api/public/bookings", {
    userId,
    carId,
  });

  return response.data;
}

export async function getActiveBooking(userId: string): Promise<BookingView | null> {
  const response = await httpClient.get<BookingView>(`/api/public/bookings/active/${userId}`, {
    validateStatus: (status) => status === 200 || status === 204,
  });

  if (response.status === 204) {
    return null;
  }

  return response.data;
}

export async function cancelBooking(userId: string, bookingId: string): Promise<BookingView> {
  const response = await httpClient.post<BookingView>("/api/public/bookings/cancel", {
    userId,
    bookingId,
  });

  return response.data;
}

export async function startRental(userId: string, carId: string): Promise<RentalStartResult> {
  const response = await httpClient.post<RentalStartResult>("/api/public/rentals/start", {
    userId,
    carId,
  });

  return response.data;
}

export async function finishRental(
  userId: string,
  tripId: string,
  batteryPercent: number,
  latitude: number,
  longitude: number,
): Promise<RentalFinishResult> {
  const response = await httpClient.post<RentalFinishResult>("/api/public/rentals/finish", {
    userId,
    tripId,
    batteryPercent,
    latitude,
    longitude,
  });

  return response.data;
}

export async function addTripCheckpoint(
  tripId: string,
  latitude: number,
  longitude: number,
  timestamp: string,
): Promise<TripView> {
  const response = await httpClient.post<TripView>("/api/public/rentals/checkpoints", {
    tripId,
    latitude,
    longitude,
    timestamp,
  });

  return response.data;
}

export async function getActiveTrip(userId: string): Promise<TripView | null> {
  const response = await httpClient.get<TripView>(`/api/public/trips/active/${userId}`, {
    validateStatus: (status) => status === 200 || status === 204,
  });

  if (response.status === 204) {
    return null;
  }

  return response.data;
}

export async function getTripRoute(tripId: string): Promise<RoutePoint[]> {
  const response = await httpClient.get<RoutePoint[]>(`/api/public/trips/${tripId}/route`);
  return response.data;
}

export async function topUpWallet(userId: string, amount: number): Promise<UserProfile> {
  const response = await httpClient.post<UserProfile>("/api/public/wallet/top-up", {
    userId,
    amount,
  });

  return response.data;
}
