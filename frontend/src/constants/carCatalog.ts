export interface CarCatalogItem {
  classLabel: string;
  rangeKilometers: number;
  transmission: string;
  seatsCount: number;
}

const defaultItem: CarCatalogItem = {
  classLabel: "Комфорт",
  rangeKilometers: 250,
  transmission: "Автомат",
  seatsCount: 5,
};

const catalogByCarId: Record<string, CarCatalogItem> = {
  "d95dd3fb-5c4b-467e-a7fb-a5f26f6d6aa3": {
    classLabel: "Электро",
    rangeKilometers: 320,
    transmission: "Автомат",
    seatsCount: 5,
  },
  "bc60f2f8-5964-4f4f-a258-9c4259be2bc2": {
    classLabel: "Комфорт",
    rangeKilometers: 430,
    transmission: "Автомат",
    seatsCount: 5,
  },
  "4d5586b4-cf40-48a6-aef8-c3f8f8c5602b": {
    classLabel: "Эконом",
    rangeKilometers: 510,
    transmission: "Автомат",
    seatsCount: 5,
  },
  "0ca92258-f71d-4f2a-a21c-b43d7448f5f2": {
    classLabel: "Комфорт+",
    rangeKilometers: 460,
    transmission: "Автомат",
    seatsCount: 5,
  },
};

export function getCarCatalogItem(carId: string): CarCatalogItem {
  return catalogByCarId[carId] ?? defaultItem;
}
