import { STATUS_META } from "../constants/data";

export default function StatusBadge({ status }) {
  const meta = STATUS_META[status] ?? { color: "#666", bg: "#eee", label: status };

  return (
    <span
      className="badge"
      style={{ background: meta.bg, color: meta.color }}
    >
      <span className="badge-dot" style={{ background: meta.color }} />
      {meta.label}
    </span>
  );
}
