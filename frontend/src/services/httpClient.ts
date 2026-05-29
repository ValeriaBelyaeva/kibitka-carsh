import axios from "axios";

const defaultBaseUrl = "http://localhost:8080";

export const httpClient = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL ?? defaultBaseUrl,
  timeout: 10000,
});
