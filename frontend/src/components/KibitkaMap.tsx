import { useEffect, useMemo, useRef } from "react";
import maplibregl, { GeoJSONSource, LngLatBounds } from "maplibre-gl";
import type { CarCard, RoutePoint } from "../types/contracts";
import type { MapPoint } from "../constants/demoRoutes";

interface KibitkaMapProps {
  cars: CarCard[];
  selectedCarId: string | null;
  travelledRoutePoints: RoutePoint[];
  plannedRoutePoints: MapPoint[];
  movingPoint: MapPoint | null;
  onSelectCar: (carId: string) => void;
}

const defaultCenter: [number, number] = [30.31413, 59.93863];
const mapStyleUrl = "https://tiles.openfreemap.org/styles/bright";

export function KibitkaMap({
  cars,
  selectedCarId,
  travelledRoutePoints,
  plannedRoutePoints,
  movingPoint,
  onSelectCar,
}: KibitkaMapProps) {
  const mapContainerRef = useRef<HTMLDivElement | null>(null);
  const mapRef = useRef<maplibregl.Map | null>(null);
  const routeAnimationFrameRef = useRef<number | null>(null);
  const currentMovingPointRef = useRef<MapPoint | null>(null);

  const selectedCar = useMemo(() => {
    if (!selectedCarId) {
      return null;
    }

    return cars.find((car) => car.id === selectedCarId) ?? null;
  }, [cars, selectedCarId]);

  useEffect(() => {
    if (!mapContainerRef.current || mapRef.current) {
      return;
    }

    const map = new maplibregl.Map({
      container: mapContainerRef.current,
      style: mapStyleUrl,
      center: defaultCenter,
      zoom: 12.5,
      pitch: 50,
      bearing: -24,
      canvasContextAttributes: { antialias: true },
    });

    mapRef.current = map;

    map.addControl(new maplibregl.NavigationControl(), "top-right");

    map.on("load", () => {
      tryAddBuildingExtrusions(map);
      ensureCarsLayers(map);
      ensurePlannedRouteLayers(map);
      ensureTravelledRouteLayers(map);
      ensureMovingPointLayers(map);
    });

    map.on("click", "kibitka-cars-layer", (event) => {
      const feature = event.features?.[0];
      const carId = feature?.properties?.id as string | undefined;

      if (!carId) {
        return;
      }

      onSelectCar(carId);
    });

    map.on("mouseenter", "kibitka-cars-layer", () => {
      map.getCanvas().style.cursor = "pointer";
    });

    map.on("mouseleave", "kibitka-cars-layer", () => {
      map.getCanvas().style.cursor = "";
    });

    return () => {
      if (routeAnimationFrameRef.current) {
        window.cancelAnimationFrame(routeAnimationFrameRef.current);
      }

      map.remove();
      mapRef.current = null;
      currentMovingPointRef.current = null;
    };
  }, [onSelectCar]);

  useEffect(() => {
    const map = mapRef.current;

    if (!map) {
      return;
    }

    const carsSource = map.getSource("kibitka-cars") as GeoJSONSource | undefined;

    if (!carsSource) {
      return;
    }

    carsSource.setData(buildCarsGeoJson(cars));
    map.setFilter("kibitka-selected-car-layer", ["==", ["get", "id"], selectedCarId ?? ""]);

    if (selectedCar) {
      map.easeTo({
        center: [selectedCar.longitude, selectedCar.latitude],
        duration: 650,
        zoom: Math.max(map.getZoom(), 13.5),
      });
    }
  }, [cars, selectedCar, selectedCarId]);

  useEffect(() => {
    const map = mapRef.current;

    if (!map) {
      return;
    }

    const plannedRouteSource = map.getSource("kibitka-planned-route") as GeoJSONSource | undefined;
    const travelledRouteSource = map.getSource("kibitka-travelled-route") as GeoJSONSource | undefined;

    if (!plannedRouteSource || !travelledRouteSource) {
      return;
    }

    plannedRouteSource.setData(buildLineGeoJson(plannedRoutePoints));

    const travelledPoints = travelledRoutePoints.map((point) => ({
      latitude: point.latitude,
      longitude: point.longitude,
    }));

    travelledRouteSource.setData(buildLineGeoJson(travelledPoints));

    if (plannedRoutePoints.length > 1) {
      fitMapToRoute(map, plannedRoutePoints);
    }
  }, [plannedRoutePoints, travelledRoutePoints]);

  useEffect(() => {
    const map = mapRef.current;

    if (!map) {
      return;
    }

    const movingPointSource = map.getSource("kibitka-moving-point") as GeoJSONSource | undefined;

    if (!movingPointSource) {
      return;
    }

    if (!movingPoint) {
      movingPointSource.setData(buildPointGeoJson(null));
      currentMovingPointRef.current = null;
      return;
    }

    if (routeAnimationFrameRef.current) {
      window.cancelAnimationFrame(routeAnimationFrameRef.current);
      routeAnimationFrameRef.current = null;
    }

    const previousPoint = currentMovingPointRef.current;

    if (!previousPoint) {
      movingPointSource.setData(buildPointGeoJson(movingPoint));
      currentMovingPointRef.current = movingPoint;
      return;
    }

    const animationDurationMs = 1800;
    let startTimestamp = 0;

    const animate = (timestamp: number) => {
      if (startTimestamp === 0) {
        startTimestamp = timestamp;
      }

      const progress = Math.min((timestamp - startTimestamp) / animationDurationMs, 1);
      const latitude = previousPoint.latitude + ((movingPoint.latitude - previousPoint.latitude) * progress);
      const longitude = previousPoint.longitude + ((movingPoint.longitude - previousPoint.longitude) * progress);

      movingPointSource.setData(
        buildPointGeoJson({
          latitude,
          longitude,
        }),
      );

      if (progress < 1) {
        routeAnimationFrameRef.current = window.requestAnimationFrame(animate);
      } else {
        currentMovingPointRef.current = movingPoint;
      }
    };

    routeAnimationFrameRef.current = window.requestAnimationFrame(animate);
  }, [movingPoint]);

  return <div className="map-container" ref={mapContainerRef} />;
}

function buildCarsGeoJson(cars: CarCard[]): GeoJSON.FeatureCollection<GeoJSON.Point> {
  const features: GeoJSON.Feature<GeoJSON.Point>[] = [];

  for (const car of cars) {
    features.push({
      type: "Feature",
      geometry: {
        type: "Point",
        coordinates: [car.longitude, car.latitude],
      },
      properties: {
        id: car.id,
        accentColor: car.accentColor,
      },
    });
  }

  return {
    type: "FeatureCollection",
    features,
  };
}

function buildLineGeoJson(points: MapPoint[]): GeoJSON.FeatureCollection {
  if (points.length < 2) {
    return {
      type: "FeatureCollection",
      features: [],
    };
  }

  return {
    type: "FeatureCollection",
    features: [
      {
        type: "Feature",
        geometry: {
          type: "LineString",
          coordinates: points.map((point) => [point.longitude, point.latitude]),
        },
        properties: {},
      },
    ],
  };
}

function buildPointGeoJson(point: MapPoint | null): GeoJSON.FeatureCollection<GeoJSON.Point> {
  if (!point) {
    return {
      type: "FeatureCollection",
      features: [],
    };
  }

  return {
    type: "FeatureCollection",
    features: [
      {
        type: "Feature",
        geometry: {
          type: "Point",
          coordinates: [point.longitude, point.latitude],
        },
        properties: {},
      },
    ],
  };
}

function ensureCarsLayers(map: maplibregl.Map) {
  if (!map.getSource("kibitka-cars")) {
    map.addSource("kibitka-cars", {
      type: "geojson",
      data: buildCarsGeoJson([]),
    });
  }

  if (!map.getLayer("kibitka-cars-layer")) {
    map.addLayer({
      id: "kibitka-cars-layer",
      type: "circle",
      source: "kibitka-cars",
      paint: {
        "circle-radius": 5,
        "circle-color": "#ffffff",
        "circle-stroke-color": "#3347FF",
        "circle-stroke-width": 2,
        "circle-opacity": 0.96,
      },
    });
  }

  if (!map.getLayer("kibitka-selected-car-layer")) {
    map.addLayer({
      id: "kibitka-selected-car-layer",
      type: "circle",
      source: "kibitka-cars",
      paint: {
        "circle-radius": 15,
        "circle-color": "rgba(21, 21, 255, 0.16)",
        "circle-stroke-color": "#1515FF",
        "circle-stroke-width": 3,
      },
      filter: ["==", ["get", "id"], ""],
    });
  }
}

function ensurePlannedRouteLayers(map: maplibregl.Map) {
  if (!map.getSource("kibitka-planned-route")) {
    map.addSource("kibitka-planned-route", {
      type: "geojson",
      data: buildLineGeoJson([]),
    });
  }

  if (!map.getLayer("kibitka-planned-route-line")) {
    map.addLayer({
      id: "kibitka-planned-route-line",
      type: "line",
      source: "kibitka-planned-route",
      paint: {
        "line-color": "#1515FF",
        "line-width": 4,
        "line-opacity": 0.86,
        "line-dasharray": [2, 1],
      },
    });
  }
}

function ensureTravelledRouteLayers(map: maplibregl.Map) {
  if (!map.getSource("kibitka-travelled-route")) {
    map.addSource("kibitka-travelled-route", {
      type: "geojson",
      data: buildLineGeoJson([]),
    });
  }

  if (!map.getLayer("kibitka-travelled-route-line")) {
    map.addLayer({
      id: "kibitka-travelled-route-line",
      type: "line",
      source: "kibitka-travelled-route",
      paint: {
        "line-color": "#1515FF",
        "line-width": 6,
        "line-opacity": 0.94,
      },
    });
  }
}

function ensureMovingPointLayers(map: maplibregl.Map) {
  if (!map.getSource("kibitka-moving-point")) {
    map.addSource("kibitka-moving-point", {
      type: "geojson",
      data: buildPointGeoJson(null),
    });
  }

  if (!map.getLayer("kibitka-moving-point-glow")) {
    map.addLayer({
      id: "kibitka-moving-point-glow",
      type: "circle",
      source: "kibitka-moving-point",
      paint: {
        "circle-radius": 20,
        "circle-color": "rgba(21, 21, 255, 0.18)",
      },
    });
  }

  if (!map.getLayer("kibitka-moving-point-core")) {
    map.addLayer({
      id: "kibitka-moving-point-core",
      type: "circle",
      source: "kibitka-moving-point",
      paint: {
        "circle-radius": 8,
        "circle-color": "#1515FF",
        "circle-stroke-color": "#ffffff",
        "circle-stroke-width": 3,
      },
    });
  }
}

function tryAddBuildingExtrusions(map: maplibregl.Map) {
  if (map.getLayer("kibitka-3d-buildings")) {
    return;
  }

  const style = map.getStyle();

  if (!style.layers) {
    return;
  }

  const buildingLayer = style.layers.find((layer) => {
    if (!("source-layer" in layer)) {
      return false;
    }

    return layer["source-layer"] === "building";
  });

  if (!buildingLayer || !("source" in buildingLayer)) {
    return;
  }

  const firstLabelLayer = style.layers.find((layer) => {
    if (layer.type !== "symbol") {
      return false;
    }

    const textField = (layer.layout as { [key: string]: unknown } | undefined)?.["text-field"];
    return typeof textField === "string" || Array.isArray(textField);
  });

  map.addLayer(
    {
      id: "kibitka-3d-buildings",
      source: buildingLayer.source,
      "source-layer": "building",
      type: "fill-extrusion",
      minzoom: 13,
      paint: {
        "fill-extrusion-color": "#D9E5FF",
        "fill-extrusion-opacity": 0.62,
        "fill-extrusion-height": ["coalesce", ["get", "render_height"], ["get", "height"], 8],
        "fill-extrusion-base": ["coalesce", ["get", "render_min_height"], ["get", "min_height"], 0],
      },
    },
    firstLabelLayer?.id,
  );
}

function fitMapToRoute(map: maplibregl.Map, points: MapPoint[]) {
  const bounds = new LngLatBounds();

  for (const point of points) {
    bounds.extend([point.longitude, point.latitude]);
  }

  map.fitBounds(bounds, {
    padding: 64,
    duration: 900,
    pitch: 46,
    bearing: -24,
    maxZoom: 15,
  });
}
