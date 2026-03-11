import Icon from "../components/Icon";
import StatusBadge from "../components/StatusBadge";

export default function DashboardPage({ packages, onNavigate }) {
  const total        = packages.length;
  const delivered    = packages.filter((p) => p.status === "DELIVERED").length;
  const inTransit    = packages.filter((p) => p.status === "IN_TRANSIT").length;
  const totalRevenue = packages.reduce((sum, p) => sum + (p.deliveryCost || 0), 0);

  const stats = [
    { label: "Total Packages", value: total,                  sub: "All time",                           color: "var(--ink)" },
    { label: "In Transit",     value: inTransit,              sub: "Active deliveries",                  color: "#8B5CF6" },
    { label: "Delivered",      value: delivered,              sub: `${total ? Math.round(delivered / total * 100) : 0}% completion`, color: "#10B981" },
    { label: "Revenue",        value: `${totalRevenue.toFixed(0)}`, sub: "Total billed",               color: "var(--rust)" },
  ];

  const fleetRows = [
    { label: "Pending Pickup", status: "PENDING",    color: "#F59E0B" },
    { label: "Scheduled",      status: "SCHEDULED",  color: "#3B82F6" },
    { label: "In Transit",     status: "IN_TRANSIT", color: "#8B5CF6" },
    { label: "Delivered",      status: "DELIVERED",  color: "#10B981" },
  ];

  return (
    <div>
      {/* Page header */}
      <div className="page-header">
        <h1>Courier <span>Command</span></h1>
        <p>
          Real-time logistics overview —{" "}
          {new Date().toLocaleDateString("en-US", {
            weekday: "long", year: "numeric", month: "long", day: "numeric",
          })}
        </p>
      </div>

      {/* Stat cards */}
      <div className="grid-4" style={{ marginBottom: 24 }}>
        {stats.map((s) => (
          <div className="card stat-card" key={s.label}>
            <div className="stat-label">{s.label}</div>
            <div className="stat-value" style={{ color: s.color }}>{s.value}</div>
            <div className="stat-sub">{s.sub}</div>
          </div>
        ))}
      </div>

      {/* Recent packages + Fleet status */}
      <div className="grid-2">
        {/* Recent packages */}
        <div className="card">
          <div style={{ fontWeight: 800, fontSize: 16, marginBottom: 16, letterSpacing: "-0.3px" }}>
            Recent Packages
          </div>
          {packages.slice(-4).reverse().map((pkg) => (
            <div
              key={pkg.id}
              style={{
                display: "flex", justifyContent: "space-between", alignItems: "center",
                padding: "10px 0", borderBottom: "1px solid var(--cloud)",
              }}
            >
              <div>
                <div style={{ fontWeight: 700, fontSize: 13 }}>{pkg.name}</div>
                <div className="mono" style={{ fontSize: 11, color: "var(--silver)", marginTop: 2 }}>{pkg.id}</div>
              </div>
              <StatusBadge status={pkg.status} />
            </div>
          ))}
          <button
            className="btn btn-secondary btn-sm"
            style={{ marginTop: 16, width: "100%" }}
            onClick={() => onNavigate("list")}
          >
            View All Packages <Icon name="chevron" size={14} />
          </button>
        </div>

        {/* Fleet status */}
        <div className="card">
          <div style={{ fontWeight: 800, fontSize: 16, marginBottom: 16, letterSpacing: "-0.3px" }}>
            Fleet Status
          </div>
          {fleetRows.map((row) => {
            const count = packages.filter((p) => p.status === row.status).length;
            return (
              <div key={row.status} style={{ marginBottom: 14 }}>
                <div style={{ display: "flex", justifyContent: "space-between", marginBottom: 4 }}>
                  <span style={{ fontSize: 12, fontWeight: 600 }}>{row.label}</span>
                  <span className="mono" style={{ fontSize: 12, fontWeight: 700 }}>{count}</span>
                </div>
                <div className="progress-bar-wrap">
                  <div
                    className="progress-bar"
                    style={{ width: total ? `${(count / total) * 100}%` : "0%", background: row.color }}
                  />
                </div>
              </div>
            );
          })}
          <button
            className="btn btn-primary btn-sm"
            style={{ marginTop: 16, width: "100%" }}
            onClick={() => onNavigate("create")}
          >
            <Icon name="plus" size={14} /> New Package
          </button>
        </div>
      </div>
    </div>
  );
}
