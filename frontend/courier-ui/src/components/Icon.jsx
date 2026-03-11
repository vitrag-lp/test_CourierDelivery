import { icons } from "../constants/icons";

export default function Icon({ name, d: pathOverride, size = 20, color = "currentColor", strokeWidth = 1.8 }) {
  const d = pathOverride ?? icons[name];
  if (!d) return null;

  return (
    <svg
      width={size}
      height={size}
      viewBox="0 0 24 24"
      fill="none"
      stroke={color}
      strokeWidth={strokeWidth}
      strokeLinecap="round"
      strokeLinejoin="round"
    >
      {Array.isArray(d)
        ? d.map((p, i) => <path key={i} d={p} />)
        : <path d={d} />}
    </svg>
  );
}
