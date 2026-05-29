export interface UserProfile {
  id: string;
  fullName: string;
  phoneNumber: string;
  balance: number;
  status: string;
  hasActiveTrip: boolean;
}

export interface CarCard {
  id: string;
  displayName: string;
  plateNumber: string;
  accentColor: string;
  batteryPercent: number;
  status: string;
  latitude: number;
  longitude: number;
}

export interface RoutePoint {
  latitude: number;
  longitude: number;
  timestampUtc: string;
}

export interface TripView {
  id: string;
  userId: string;
  carId: string;
  status: string;
  startedAtUtc: string;
  completedAtUtc: string | null;
  totalPrice: number;
  totalDistanceKilometers: number;
  routePoints: RoutePoint[];
}

export interface BookingView {
  id: string;
  userId: string;
  carId: string;
  status: string;
  createdAtUtc: string;
  expiresAtUtc: string;
  confirmedAtUtc: string | null;
  cancelledAtUtc: string | null;
  remainingTtlSeconds: number;
}

export interface PricingView {
  unlockFee: number;
  minuteFee: number;
  kilometerFee: number;
  hourFee: number;
}

export interface AuthSession {
  accessToken: string;
  user: UserProfile;
  pricing: PricingView;
  activeTrip: TripView | null;
}

export interface RentalStartResult {
  user: UserProfile;
  trip: TripView;
}

export interface RentalFinishResult {
  user: UserProfile;
  trip: TripView;
}

export interface CrmDashboard {
  usersCount: number;
  carsCount: number;
  activeTripsCount: number;
  revenueTotal: number;
  averageTripPrice: number;
  pricingUpdatedAtUtc: string;
}

export interface CrmUser {
  id: string;
  fullName: string;
  phoneNumber: string;
  balance: number;
  status: string;
  activeTripId: string | null;
}

export interface CrmCar {
  id: string;
  brand: string;
  model: string;
  plateNumber: string;
  status: string;
  batteryPercent: number;
  updatedAtUtc: string;
  latitude: number;
  longitude: number;
  accentColor: string;
}

export interface CrmTrip {
  id: string;
  userId: string;
  carId: string;
  status: string;
  startedAtUtc: string;
  completedAtUtc: string | null;
  totalPrice: number;
  totalDistanceKilometers: number;
  routePointsCount: number;
}

export interface CrmDriverProfile {
  id: string;
  userId: string;
  licenseNumber: string;
  licenseIssuedAt: string;
  licenseExpiresAt: string;
  status: string;
  verifiedAtUtc: string | null;
  rejectionReason: string | null;
}

export interface CrmBooking {
  id: string;
  userId: string;
  carId: string;
  status: string;
  createdAtUtc: string;
  expiresAtUtc: string;
  confirmedAtUtc: string | null;
  cancelledAtUtc: string | null;
}

export interface CrmPayment {
  id: string;
  tripId: string;
  userId: string;
  amount: number;
  status: string;
  paymentMethod: string;
  providerReference: string | null;
  createdAtUtc: string;
  capturedAtUtc: string | null;
}

export interface CrmPricing {
  unlockFee: number;
  minuteFee: number;
  kilometerFee: number;
  hourFee: number;
  updatedAtUtc: string;
}

export interface ApiError {
  statusCode: number;
  errorType: string;
  message: string;
  timestampUtc: string;
}
