export function getCarPlaceholderImage(carId: string): string {
  switch (carId) {
    case "d95dd3fb-5c4b-467e-a7fb-a5f26f6d6aa3":
      return "/cars/placeholder-1.svg";
    case "bc60f2f8-5964-4f4f-a258-9c4259be2bc2":
      return "/cars/placeholder-2.svg";
    case "4d5586b4-cf40-48a6-aef8-c3f8f8c5602b":
      return "/cars/placeholder-3.svg";
    case "0ca92258-f71d-4f2a-a21c-b43d7448f5f2":
      return "/cars/placeholder-4.svg";
    default:
      return "/cars/placeholder-1.svg";
  }
}
