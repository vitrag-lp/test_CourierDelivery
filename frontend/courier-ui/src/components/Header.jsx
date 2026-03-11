import Icon from "./Icon";
import { NAV_ITEMS } from "../constants/data";

export default function Header({ activePage, onNavigate }) {
  return (
    <header className="header">
      <div className="header-logo">
        <div className="dot" />
        COURIER
      </div>

      <nav className="nav">
        {NAV_ITEMS.map((item) => (
          <button
            key={item.id}
            className={`nav-btn ${activePage === item.id ? "active" : ""}`}
            onClick={() => onNavigate(item.id)}
          >
            <Icon name={item.iconKey} size={15} />
            {item.label}
          </button>
        ))}
      </nav>
    </header>
  );
}
