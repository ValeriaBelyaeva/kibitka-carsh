export type RouteDirection = "toPointB" | "toPointA";

export interface MapPoint {
  latitude: number;
  longitude: number;
}

export interface CarDemoRoute {
  pointA: MapPoint;
  pointB: MapPoint;
  routeToPointB: MapPoint[];
  routeToPointA: MapPoint[];
}

export interface CarRouteRuntimeState {
  direction: RouteDirection;
  index: number;
}

const fallbackCenter: MapPoint = {
  latitude: 59.93863,
  longitude: 30.31413,
};

const demoRoutesByCarId: Record<string, CarDemoRoute> = {
  "d95dd3fb-5c4b-467e-a7fb-a5f26f6d6aa3": {
    pointA: { latitude: 59.93694, longitude: 30.31456 },
    pointB: { latitude: 59.94422, longitude: 30.352 },
    routeToPointB: [
      { latitude: 59.93694, longitude: 30.31456 },
      { latitude: 59.9376, longitude: 30.32021 },
      { latitude: 59.93834, longitude: 30.32698 },
      { latitude: 59.93951, longitude: 30.33446 },
      { latitude: 59.94122, longitude: 30.34179 },
      { latitude: 59.94291, longitude: 30.34731 },
      { latitude: 59.94422, longitude: 30.352 },
    ],
    routeToPointA: [
      { latitude: 59.94422, longitude: 30.352 },
      { latitude: 59.94602, longitude: 30.34535 },
      { latitude: 59.94531, longitude: 30.33665 },
      { latitude: 59.9423, longitude: 30.32884 },
      { latitude: 59.9395, longitude: 30.32226 },
      { latitude: 59.93772, longitude: 30.31735 },
      { latitude: 59.93694, longitude: 30.31456 },
    ],
  },
  "bc60f2f8-5964-4f4f-a258-9c4259be2bc2": {
    pointA: { latitude: 59.93093, longitude: 30.35241 },
    pointB: { latitude: 59.9421, longitude: 30.2887 },
    routeToPointB: [
      { latitude: 59.93093, longitude: 30.35241 },
      { latitude: 59.93154, longitude: 30.34398 },
      { latitude: 59.93367, longitude: 30.33346 },
      { latitude: 59.93565, longitude: 30.32355 },
      { latitude: 59.9381, longitude: 30.31267 },
      { latitude: 59.94024, longitude: 30.30109 },
      { latitude: 59.9421, longitude: 30.2887 },
    ],
    routeToPointA: [
      { latitude: 59.9421, longitude: 30.2887 },
      { latitude: 59.93922, longitude: 30.29612 },
      { latitude: 59.9364, longitude: 30.30566 },
      { latitude: 59.93403, longitude: 30.31761 },
      { latitude: 59.93246, longitude: 30.32858 },
      { latitude: 59.93148, longitude: 30.34095 },
      { latitude: 59.93093, longitude: 30.35241 },
    ],
  },
  "4d5586b4-cf40-48a6-aef8-c3f8f8c5602b": {
    pointA: { latitude: 59.95165, longitude: 30.31684 },
    pointB: { latitude: 59.92591, longitude: 30.29686 },
    routeToPointB: [
      { latitude: 59.95165, longitude: 30.31684 },
      { latitude: 59.94771, longitude: 30.3149 },
      { latitude: 59.94375, longitude: 30.31131 },
      { latitude: 59.93948, longitude: 30.30716 },
      { latitude: 59.93531, longitude: 30.30345 },
      { latitude: 59.93038, longitude: 30.29936 },
      { latitude: 59.92591, longitude: 30.29686 },
    ],
    routeToPointA: [
      { latitude: 59.92591, longitude: 30.29686 },
      { latitude: 59.92862, longitude: 30.30561 },
      { latitude: 59.93199, longitude: 30.31228 },
      { latitude: 59.93611, longitude: 30.31656 },
      { latitude: 59.94065, longitude: 30.31974 },
      { latitude: 59.94618, longitude: 30.31991 },
      { latitude: 59.95165, longitude: 30.31684 },
    ],
  },
  "0ca92258-f71d-4f2a-a21c-b43d7448f5f2": {
    pointA: { latitude: 59.91845, longitude: 30.31916 },
    pointB: { latitude: 59.93416, longitude: 30.38857 },
    routeToPointB: [
      { latitude: 59.91845, longitude: 30.31916 },
      { latitude: 59.92116, longitude: 30.32889 },
      { latitude: 59.92431, longitude: 30.34021 },
      { latitude: 59.92774, longitude: 30.35209 },
      { latitude: 59.9306, longitude: 30.36319 },
      { latitude: 59.93259, longitude: 30.37613 },
      { latitude: 59.93416, longitude: 30.38857 },
    ],
    routeToPointA: [
      { latitude: 59.93416, longitude: 30.38857 },
      { latitude: 59.93216, longitude: 30.37691 },
      { latitude: 59.92877, longitude: 30.36566 },
      { latitude: 59.92547, longitude: 30.35281 },
      { latitude: 59.92259, longitude: 30.34183 },
      { latitude: 59.92049, longitude: 30.32969 },
      { latitude: 59.91845, longitude: 30.31916 },
    ],
  },
};

export function getDemoRouteForCar(carId: string): CarDemoRoute {
  const route = demoRoutesByCarId[carId];

  if (route) {
    return route;
  }

  return {
    pointA: fallbackCenter,
    pointB: fallbackCenter,
    routeToPointB: [fallbackCenter],
    routeToPointA: [fallbackCenter],
  };
}

export function getActiveRoutePoints(route: CarDemoRoute, direction: RouteDirection): MapPoint[] {
  return direction === "toPointB" ? route.routeToPointB : route.routeToPointA;
}

export function calculateNearestRouteRuntimeState(route: CarDemoRoute, location: MapPoint): CarRouteRuntimeState {
  const toB = findNearestPointIndex(route.routeToPointB, location);
  const toA = findNearestPointIndex(route.routeToPointA, location);

  if (toB.distance <= toA.distance) {
    return {
      direction: "toPointB",
      index: toB.index,
    };
  }

  return {
    direction: "toPointA",
    index: toA.index,
  };
}

export function estimateDistanceKilometers(points: MapPoint[]): number {
  if (points.length < 2) {
    return 0;
  }

  let distance = 0;

  for (let i = 1; i < points.length; i += 1) {
    distance += calculateDistanceKilometers(points[i - 1], points[i]);
  }

  return distance;
}

function findNearestPointIndex(routePoints: MapPoint[], location: MapPoint): { index: number; distance: number } {
  if (routePoints.length === 0) {
    return { index: 0, distance: Number.MAX_SAFE_INTEGER };
  }

  let nearestIndex = 0;
  let nearestDistance = Number.MAX_SAFE_INTEGER;

  for (let index = 0; index < routePoints.length; index += 1) {
    const distance = calculateDistanceKilometers(routePoints[index], location);

    if (distance < nearestDistance) {
      nearestDistance = distance;
      nearestIndex = index;
    }
  }

  return { index: nearestIndex, distance: nearestDistance };
}

function calculateDistanceKilometers(from: MapPoint, to: MapPoint): number {
  const earthRadius = 6371;
  const deltaLatitude = degreesToRadians(to.latitude - from.latitude);
  const deltaLongitude = degreesToRadians(to.longitude - from.longitude);

  const fromLatitudeRadians = degreesToRadians(from.latitude);
  const toLatitudeRadians = degreesToRadians(to.latitude);

  const a = Math.sin(deltaLatitude / 2) ** 2
    + Math.cos(fromLatitudeRadians)
      * Math.cos(toLatitudeRadians)
      * Math.sin(deltaLongitude / 2) ** 2;

  const c = 2 * Math.atan2(Math.sqrt(a), Math.sqrt(1 - a));

  return earthRadius * c;
}

function degreesToRadians(degrees: number): number {
  return degrees * (Math.PI / 180);
}
