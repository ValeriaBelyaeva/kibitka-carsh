export type AppScreen = "map" | "trip" | "wallet" | "crm";

interface BottomNavProps {
  activeScreen: AppScreen;
  onChangeScreen: (screen: AppScreen) => void;
}

export function BottomNav({ activeScreen, onChangeScreen }: BottomNavProps) {
  const screens: { id: AppScreen; label: string }[] = [
    { id: "map", label: "Карта" },
    { id: "trip", label: "Поездка" },
    { id: "wallet", label: "Кошелёк" },
    { id: "crm", label: "CRM" },
  ];
  const activeIndex = Math.max(0, screens.findIndex((item) => item.id === activeScreen));

  return (
    <nav className="bottom-nav">
      <span className="bottom-nav__indicator" style={{ transform: `translateX(${activeIndex * 100}%)` }} />
      {screens.map((item) => (
        <button
          key={item.id}
          type="button"
          className={activeScreen === item.id ? "nav-button nav-button_active" : "nav-button"}
          onClick={() => onChangeScreen(item.id)}
        >
          {item.label}
        </button>
      ))}
    </nav>
  );
}
