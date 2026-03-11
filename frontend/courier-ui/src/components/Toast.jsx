import { useEffect } from "react";
import Icon from "./Icon";

export default function Toast({ message, onClose }) {
  useEffect(() => {
    const timer = setTimeout(onClose, 3000);
    return () => clearTimeout(timer);
  }, [onClose]);

  return (
    <div className="toast">
      <Icon name="check" size={16} color="#10B981" />
      {message}
    </div>
  );
}
