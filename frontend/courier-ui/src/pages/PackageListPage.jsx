import { useState } from "react";
import Icon from "../components/Icon";
import StatusBadge from "../components/StatusBadge";
import { STATUS_META } from "../constants/data";

export default function PackageListPage({ packages, onView, onDelete }) {
  const [search, setSearch] = useState("");
  const [filter, setFilter] = useState("ALL");

  const filtered = packages.filter((p) => {
    const matchSearch =
      p.name.toLowerCase().includes(search.toLowerCase()) ||
      p.id.includes(search.toUpperCase());
    const matchFilter = filter === "ALL" || p.status === filter;
    return matchSearch && matchFilter;
  });

  const filterTabs = ["ALL", "PENDING", "SCHEDULED", "IN_TRANSIT", "DELIVERED"];

  return (
    <div>
      {/* Page header */}
      <div className="page-header">
        <h1>Package <span>Registry</span></h1>
        <p>{packages.length} total shipments tracked in the system</p>
      </div>

      {/* Search */}
      <div className="search-bar">
        <Icon name="search" size={16} color="var(--silver)" />
        <input
          placeholder="Search by name or ID…"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
        />
        {search && (
          <button
            style={{ background: "none", border: "none", cursor: "pointer", color: "var(--silver)" }}
            onClick={() => setSearch("")}
          >
            <Icon name="close" size={14} />
          </button>
        )}
      </div>

      {/* Filter tabs */}
      <div className="filter-tabs">
        {filterTabs.map((s) => (
          <button
            key={s}
            className={`filter-tab ${filter === s ? "active" : ""}`}
            onClick={() => setFilter(s)}
          >
            {s === "ALL"
              ? `All (${packages.length})`
              : `${STATUS_META[s]?.label} (${packages.filter((p) => p.status === s).length})`}
          </button>
        ))}
      </div>

      {/* Table */}
      <div className="card" style={{ padding: 0, overflow: "hidden" }}>
        {filtered.length === 0 ? (
          <div className="empty-state">
            <div className="icon"><Icon name="box" size={48} color="var(--silver)" /></div>
            <div style={{ fontWeight: 700, fontSize: 16 }}>No packages found</div>
            <p>Try adjusting your search or filter criteria</p>
          </div>
        ) : (
          <div style={{ overflowX: "auto" }}>
            <table className="pkg-table">
              <thead>
                <tr>
                  <th>Package</th>
                  <th>Weight / Distance</th>
                  <th>Cost</th>
                  <th>Status</th>
                  <th>Created</th>
                  <th></th>
                </tr>
              </thead>
              <tbody>
                {filtered.map((pkg) => (
                  <tr key={pkg.id}>
                    <td>
                      <div className="pkg-name">{pkg.name}</div>
                      <div className="pkg-id">{pkg.id}</div>
                    </td>
                    <td>
                      <div className="pkg-meta">{pkg.weight} kg · {pkg.distance} km</div>
                      {pkg.offerCode && (
                        <div style={{ fontSize: 11, color: "var(--rust)", fontFamily: "Space Mono", marginTop: 2 }}>
                          {pkg.offerCode}
                        </div>
                      )}
                    </td>
                    <td>
                      <div style={{ fontFamily: "Space Mono", fontWeight: 700, fontSize: 14 }}>
                        ${pkg.deliveryCost?.toFixed(2)}
                      </div>
                      {pkg.discount > 0 && (
                        <div className="discount-badge" style={{ marginTop: 3 }}>-{pkg.discount}%</div>
                      )}
                    </td>
                    <td><StatusBadge status={pkg.status} /></td>
                    <td><div className="pkg-meta">{pkg.createdAt}</div></td>
                    <td>
                      <div style={{ display: "flex", gap: 6 }}>
                        <button className="btn btn-secondary btn-sm" onClick={() => onView(pkg)}>
                          <Icon name="eye" size={13} /> View
                        </button>
                        {onDelete && (
                          <button
                            className="btn btn-sm"
                            style={{ background: "#FEE2E2", color: "#991B1B", border: "1.5px solid #FECACA" }}
                            onClick={() => { if (window.confirm(`Delete ${pkg.id}?`)) onDelete(pkg.id); }}
                          >
                            <Icon name="close" size={13} />
                          </button>
                        )}
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>
    </div>
  );
}
