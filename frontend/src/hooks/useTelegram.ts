import { useEffect, useMemo } from "react";
import WebApp from "@twa-dev/sdk";

export function useTelegram() {
  useEffect(() => {
    try {
      if (WebApp.platform !== "unknown") {
        WebApp.ready();
        WebApp.expand();
      }
    } catch {
      // Telegram SDK is optional for local browser preview.
    }
  }, []);

  return useMemo(() => {
    try {
      return {
        isTelegram: WebApp.platform !== "unknown",
        platform: WebApp.platform,
        colorScheme: WebApp.colorScheme,
      };
    } catch {
      return {
        isTelegram: false,
        platform: "web",
        colorScheme: "light",
      };
    }
  }, []);
}
