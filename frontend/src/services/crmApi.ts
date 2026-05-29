import { httpClient } from "./httpClient";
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

export async function getCrmDashboard(): Promise<CrmDashboard> {
  const response = await httpClient.get<CrmDashboard>("/api/crm/dashboard");
  return response.data;
}

export async function getCrmUsers(): Promise<CrmUser[]> {
  const response = await httpClient.get<CrmUser[]>("/api/crm/users");
  return response.data;
}

export async function getCrmCars(): Promise<CrmCar[]> {
  const response = await httpClient.get<CrmCar[]>("/api/crm/cars");
  return response.data;
}

export async function getCrmTrips(): Promise<CrmTrip[]> {
  const response = await httpClient.get<CrmTrip[]>("/api/crm/trips");
  return response.data;
}

export async function getCrmDriverProfiles(): Promise<CrmDriverProfile[]> {
  const response = await httpClient.get<CrmDriverProfile[]>("/api/crm/driver-profiles");
  return response.data;
}

export async function getCrmBookings(): Promise<CrmBooking[]> {
  const response = await httpClient.get<CrmBooking[]>("/api/crm/bookings");
  return response.data;
}

export async function getCrmPayments(): Promise<CrmPayment[]> {
  const response = await httpClient.get<CrmPayment[]>("/api/crm/payments");
  return response.data;
}

export async function getCrmPricing(): Promise<CrmPricing> {
  const response = await httpClient.get<CrmPricing>("/api/crm/pricing");
  return response.data;
}

export async function updateCrmPricing(
  unlockFee: number,
  minuteFee: number,
  kilometerFee: number,
): Promise<CrmPricing> {
  const response = await httpClient.put<CrmPricing>("/api/crm/pricing", {
    unlockFee,
    minuteFee,
    kilometerFee,
  });

  return response.data;
}

export async function updateCrmCarStatus(
  carId: string,
  status: "Available" | "Maintenance",
  batteryPercent: number,
  latitude: number,
  longitude: number,
): Promise<CrmCar> {
  const response = await httpClient.put<CrmCar>("/api/crm/cars/status", {
    carId,
    status,
    batteryPercent,
    latitude,
    longitude,
  });

  return response.data;
}
