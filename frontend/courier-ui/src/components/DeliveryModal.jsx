import Icon from "./Icon";
import StatusBadge from "./StatusBadge";

export default function DeliveryModal({ pkg, onClose }) {
  const steps = [
    {
      title: "Package Created",
      desc:  `Registered on ${pkg.createdAt}`,
      done: true,
    },
    {
      title: "Offer Validated",
      desc:  pkg.offerCode
        ? `${pkg.offerCode} — ${pkg.discount}% discount applied`
        : "No offer code used",
      done: true,
    },
    {
      title: "Cost Calculated",
      desc:  `$${pkg.deliveryCost?.toFixed(2)} delivery fee confirmed`,
      done: true,
    },
    {
      title: "Vehicle Assigned",
      desc:  "Courier vehicle dispatched",
      done: pkg.status !== "PENDING",
    },
    {
      title: "In Transit",
      desc:  `Est. ${pkg.estimatedTime} travel time`,
      done: pkg.status === "IN_TRANSIT" || pkg.status === "DELIVERED",
    },
    {
      title: "Delivered",
      desc:  "Package successfully delivered",
      done: pkg.status === "DELIVERED",
    },
  ];

  const metaFields = [
    { label: "Delivery Cost", value: `$${pkg.deliveryCost?.toFixed(2)}` },
    { label: "Discount",      value: pkg.discount > 0 ? `${pkg.discount}%` : "None" },
    { label: "Weight",        value: `${pkg.weight} kg` },
    { label: "Distance",      value: `${pkg.distance} km` },
    { label: "Distance",      value: `${pkg.distance} km` },
    { label: "Est. Time",     value: pkg.estimatedDelivery || "—" },
    { label: "Created",       value: pkg.createdAt },
  ];

  return (
    <div className="overlay" onClick={(e) => e.target === e.currentTarget && onClose()}>
      <div className="modal">
        {/* ── Header ── */}
        <div className="modal-header">
          <div>
            <h2>{pkg.name}</h2>
            <div className="mono" style={{ fontSize: 12, color: "var(--silver)", marginTop: 3 }}>
              {pkg.id}
            </div>
          </div>
          <button
            style={{ background: "none", border: "none", cursor: "pointer", color: "var(--silver)" }}
            onClick={onClose}
          >
            <Icon name="close" size={20} />
          </button>
        </div>

        {/* ── Body ── */}
        <div className="modal-body">
          {/* Status row */}
          <div style={{ display: "flex", gap: 12, alignItems: "center", marginBottom: 20, flexWrap: "wrap" }}>
            <StatusBadge status={pkg.status} />
            {pkg.offerCode && (
              <span style={{ fontSize: 12, color: "var(--rust)", fontFamily: "Space Mono" }}>
                {pkg.offerCode}
              </span>
            )}
          </div>

          {/* Detail grid */}
          <div className="delivery-grid">
            {metaFields.map((f) => (
              <div className="delivery-item" key={f.label}>
                <div className="delivery-item-label">{f.label}</div>
                <div className="delivery-item-value">{f.value}</div>
              </div>
            ))}
          </div>

          {/* Timeline */}
          <div style={{ fontWeight: 800, fontSize: 14, letterSpacing: "-0.3px", marginTop: 24, marginBottom: 16 }}>
            Delivery Timeline
          </div>
          <div className="timeline">
            {steps.map((step, i) => (
              <div className="timeline-step" key={i}>
                <div className="timeline-line-wrap">
                  <div className={`timeline-dot ${step.done ? "done" : "pending"}`} />
                  {i < steps.length - 1 && <div className="timeline-connector" />}
                </div>
                <div className="timeline-content">
                  <div
                    className="timeline-title"
                    style={{ color: step.done ? "var(--ink)" : "var(--silver)" }}
                  >
                    {step.title}
                  </div>
                  <div className="timeline-desc">{step.desc}</div>
                </div>
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
}
