import { useState } from "react";

import "./styles/global.css";

import Header          from "./components/Header";
import Toast           from "./components/Toast";
import DeliveryModal   from "./components/DeliveryModal";
import Icon            from "./components/Icon";

import DashboardPage     from "./pages/DashboardPage";
import CreatePackagePage from "./pages/CreatePackagePage";
import PackageListPage   from "./pages/PackageListPage";

import { usePackages } from "./hooks/usePackages";
import { useToast }    from "./hooks/useToast";

export default function App() {
  const [page, setPage]       = useState("home");
  const [viewPkg, setViewPkg] = useState(null);

  const { packages, loading, error, fetchError, addPackage, removePackage, reload } = usePackages();
  const { toast, showToast, hideToast } = useToast();

  /** Called by CreatePackagePage on successful submission */
  const handleCreated = async (formData) => {
    const pkg = await addPackage(formData);
    showToast(`Package ${pkg.id} created successfully`);
    return pkg;
  };

  return (
    <div className="app">
      <Header activePage={page} onNavigate={setPage} />

      {/* API connectivity banner */}
      {fetchError && (
        <div style={{
          background: "#FEF3C7", borderBottom: "2px solid #F59E0B",
          padding: "10px 32px", display: "flex", alignItems: "center",
          gap: 10, fontSize: 13, color: "#92400E",
        }}>
          <Icon name="zap" size={15} color="#D97706" />
          <span><strong>API unreachable:</strong> {fetchError}</span>
          <button
            onClick={reload}
            style={{
              marginLeft: "auto", background: "#F59E0B", border: "none",
              borderRadius: 4, padding: "4px 12px", fontSize: 12,
              fontWeight: 700, cursor: "pointer", color: "white",
            }}
          >
            Retry
          </button>
        </div>
      )}

      {/* Mutation error banner */}
      {error && (
        <div style={{
          background: "#FEE2E2", borderBottom: "2px solid #EF4444",
          padding: "10px 32px", display: "flex", alignItems: "center",
          gap: 10, fontSize: 13, color: "#991B1B",
        }}>
          <Icon name="close" size={15} color="#EF4444" />
          <span><strong>Error:</strong> {error}</span>
        </div>
      )}

      <main className="main">
        {page === "home"   && <DashboardPage    packages={packages} onNavigate={setPage} />}
        {page === "create" && <CreatePackagePage onCreated={handleCreated} loading={loading} />}
        {page === "list"   && <PackageListPage   packages={packages} onView={setViewPkg} onDelete={removePackage} />}
      </main>

      {viewPkg && <DeliveryModal pkg={viewPkg} onClose={() => setViewPkg(null)} />}
      {toast   && <Toast message={toast} onClose={hideToast} />}
    </div>
  );
}
