import { useState } from "react";
import Icon from "../components/Icon";
import { MOCK_OFFERS } from "../constants/data";

export default function CreatePackagePage({ onCreated, loading }) {
  const [form, setForm] = useState({
    name: "",
    weight: "",
    distance: "",
    width: "",
    height: "",
    length: "",
    senderName: "",
    description: "",
    recipientName: "",
    senderAddress: "",
    recipientAddress: "",
    offerCode: "",
  });
  const [errors, setErrors] = useState({});
  const [result, setResult] = useState(null);

  /* ── Validation ── */
  const validate = () => {
    const e = {};
    if (!form.name.trim()) e.name = "Package name is required";
    if (!form.senderName.trim()) e.senderName = "Sender name is required";
    if (!form.description.trim()) e.description = "Description is required";
    if (!form.recipientName.trim())
      e.recipientName = "Recipient name is required";
    if (!form.senderAddress.trim())
      e.senderAddress = "Sender Address is required";
    if (!form.recipientAddress.trim())
      e.recipientAddress = "Recipient Address is required";
    if (!form.weight || isNaN(form.weight) || +form.weight <= 0)
      e.weight = "Enter a valid weight (kg)";
    if (!form.width || isNaN(form.width) || +form.width <= 0)
      e.width = "Enter a valid width (cm)";
    if (!form.height || isNaN(form.height) || +form.height <= 0)
      e.height = "Enter a valid height (cm)";
    if (!form.length || isNaN(form.length) || +form.length <= 0)
      e.length = "Enter a valid length (cm)";
    if (!form.distance || isNaN(form.distance) || +form.distance <= 0)
      e.distance = "Enter a valid distance (km)";
    return e;
  };

  /* ── Submit ── */
  const handleSubmit = async () => {
    const e = validate();
    if (Object.keys(e).length) {
      setErrors(e);
      return;
    }
    setErrors({});

    try {
      const pkg = await onCreated({
        name: form.name.trim(),
        weight: +form.weight,
        distance: +form.distance,
        width: +form.width,
        height: +form.height,
        length: +form.length,
        senderName: form.senderName.trim(),
        recipientName: form.recipientName.trim(),
        senderAddress: form.senderAddress.trim(),
        recipientAddress: form.recipientAddress.trim(),
        description: form.description.trim(),
        offerCode: form.offerCode.toUpperCase(),
      });
      setResult(pkg);
    } catch {
      /* error surfaced by hook */
    }
  };

  const handleReset = () => {
    setForm({
      name: "",
      weight: "",
      distance: "",
      width: "",
      height: "",
      length: "",
      senderName: "",
      description: "",
      recipientName: "",
      senderAddress: "",
      recipientAddress: "",
      offerCode: "",
    });
    setResult(null);
    setErrors({});
  };

  const set = (key) => (e) => setForm((f) => ({ ...f, [key]: e.target.value }));

  return (
    <div>
      <div className="page-header">
        <h1>
          Create <span>Package</span>
        </h1>
        <p>
          Register a new shipment and get instant cost &amp; delivery estimates
        </p>
      </div>

      <div className="grid-2" style={{ alignItems: "start" }}>
        {/* ── Form card ── */}
        <div className="card">
          <div
            style={{
              fontWeight: 800,
              fontSize: 16,
              marginBottom: 24,
              letterSpacing: "-0.3px",
              display: "flex",
              alignItems: "center",
              gap: 8,
            }}
          >
            <Icon name="box" size={18} color="var(--rust)" /> Package Details
          </div>

          <div className="form">
            {/* Name */}
            <div className="form-group">
              <label className="form-label">
                <Icon name="package" size={12} /> Package Name
              </label>
              <input
                className={`form-input ${errors.name ? "error" : ""}`}
                placeholder="e.g. Electronics Bundle"
                value={form.name}
                onChange={set("name")}
              />
              {errors.name && <div className="error-msg">{errors.name}</div>}
            </div>

            {/* Weight + Distance */}
            <div className="form-row">
              <div className="form-group">
                <label className="form-label">
                  <Icon name="weight" size={12} /> Weight (kg)
                </label>
                <input
                  className={`form-input ${errors.weight ? "error" : ""}`}
                  placeholder="0.0"
                  type="number"
                  min="0"
                  step="0.1"
                  value={form.weight}
                  onChange={set("weight")}
                />
                {errors.weight && (
                  <div className="error-msg">{errors.weight}</div>
                )}
              </div>
              <div className="form-group">
                <label className="form-label">
                  <Icon name="map" size={12} /> Distance (km)
                </label>
                <input
                  className={`form-input ${errors.distance ? "error" : ""}`}
                  placeholder="0"
                  type="number"
                  min="0"
                  value={form.distance}
                  onChange={set("distance")}
                />
                {errors.distance && (
                  <div className="error-msg">{errors.distance}</div>
                )}
              </div>
            </div>

            {/* length + height */}
            <div className="form-row">
              <div className="form-group">
                <label className="form-label">
                  <Icon name="length" size={12} /> Length (cm)
                </label>
                <input
                  className={`form-input ${errors.length ? "error" : ""}`}
                  placeholder="0.0"
                  type="number"
                  min="0"
                  step="0.1"
                  value={form.length}
                  onChange={set("length")}
                />
                {errors.length && (
                  <div className="error-msg">{errors.length}</div>
                )}
              </div>
              <div className="form-group">
                <label className="form-label">
                  <Icon name="map" size={12} /> Height (cm)
                </label>
                <input
                  className={`form-input ${errors.height ? "error" : ""}`}
                  placeholder="0"
                  type="number"
                  min="0"
                  value={form.height}
                  onChange={set("height")}
                />
                {errors.height && (
                  <div className="error-msg">{errors.height}</div>
                )}
              </div>
            </div>

            {/* width  */}
            <div className="form-row">
              <div className="form-group">
                <label className="form-label">
                  <Icon name="width" size={12} /> Width (cm)
                </label>
                <input
                  className={`form-input ${errors.width ? "error" : ""}`}
                  placeholder="0.0"
                  type="number"
                  min="0"
                  step="0.1"
                  value={form.width}
                  onChange={set("width")}
                />
                {errors.width && (
                  <div className="error-msg">{errors.width}</div>
                )}
              </div>
            </div>

            {/* senderName */}
            <div className="form-group">
              <label className="form-label">
                <Icon name="package" size={12} /> Sender Name
              </label>
              <input
                className={`form-input ${errors.senderName ? "error" : ""}`}
                placeholder="e.g. John Doe2"
                value={form.senderName}
                onChange={set("senderName")}
              />
              {errors.senderName && (
                <div className="error-msg">{errors.senderName}</div>
              )}
            </div>

            {/* recipientName */}
            <div className="form-group">
              <label className="form-label">
                <Icon name="package" size={12} /> Recipient Name
              </label>
              <input
                className={`form-input ${errors.recipientName ? "error" : ""}`}
                placeholder="e.g. 369, Str"
                value={form.recipientName}
                onChange={set("recipientName")}
              />
              {errors.recipientName && (
                <div className="error-msg">{errors.recipientName}</div>
              )}
            </div>

            {/* description */}
            <div className="form-group">
              <label className="form-label">
                <Icon name="package" size={12} /> Description
              </label>
              <input
                className={`form-input ${errors.description ? "error" : ""}`}
                placeholder="e.g. John Doe"
                value={form.description}
                onChange={set("description")}
              />
              {errors.description && (
                <div className="error-msg">{errors.description}</div>
              )}
            </div>

            {/* senderAddress */}
            <div className="form-group">
              <label className="form-label">
                <Icon name="package" size={12} /> Sender Address
              </label>
              <input
                className={`form-input ${errors.senderAddress ? "error" : ""}`}
                placeholder="e.g. 369, Str"
                value={form.senderAddress}
                onChange={set("senderAddress")}
              />
              {errors.senderAddress && (
                <div className="error-msg">{errors.senderAddress}</div>
              )}
            </div>

            {/* recipientAddress */}
            <div className="form-group">
              <label className="form-label">
                <Icon name="package" size={12} /> Recipient Address
              </label>
              <input
                className={`form-input ${errors.recipientAddress ? "error" : ""}`}
                placeholder="e.g. John Doe"
                value={form.recipientAddress}
                onChange={set("recipientAddress")}
              />
              {errors.recipientAddress && (
                <div className="error-msg">{errors.recipientAddress}</div>
              )}
            </div>

            {/* Offer code */}
            <div className="form-group">
              <label className="form-label">
                <Icon name="tag" size={12} /> Offer Code{" "}
                <span
                  style={{
                    fontWeight: 400,
                    textTransform: "none",
                    letterSpacing: 0,
                    color: "var(--silver)",
                  }}
                >
                  (optional)
                </span>
              </label>
              <input
                className="form-input"
                placeholder="e.g. OFR001"
                value={form.offerCode}
                onChange={set("offerCode")}
              />
              <div
                style={{ fontSize: 11, color: "var(--silver)", marginTop: 4 }}
              >
                Available: {MOCK_OFFERS.join(" · ")}
              </div>
            </div>

            {/* Actions */}
            <div style={{ display: "flex", gap: 10, marginTop: 4 }}>
              <button
                className="btn btn-primary"
                onClick={handleSubmit}
                disabled={loading}
                style={{ flex: 1 }}
              >
                {loading ? (
                  <>
                    <div className="spinner" /> Calculating…
                  </>
                ) : (
                  <>
                    <Icon name="zap" size={15} /> Calculate &amp; Create
                  </>
                )}
              </button>
              {result && (
                <button className="btn btn-secondary" onClick={handleReset}>
                  Reset
                </button>
              )}
            </div>
          </div>
        </div>

        {/* ── Result / How-it-works panel ── */}
        <div>{result ? <ResultPanel pkg={result} /> : <HowItWorksCard />}</div>
      </div>
    </div>
  );
}

function ResultPanel({ pkg }) {
  return (
    <div className="result-panel">
      <div className="result-tag">✦ Delivery Estimate</div>
      <div className="result-cost">
        <span className="currency">$</span>
        {pkg.deliveryCost.toFixed(2)}
      </div>
      
      {pkg.discount > 0 && (
        <div style={{ marginTop: 8 }}>
          <span className="discount-badge">
            <Icon name="tag" size={11} color="#059669" /> {pkg.discount}%
            discount applied
          </span>
        </div>
      )}
      <div className="result-meta">
        {[
          { label: "Package ID", value: pkg.id },
          { label: "Est. Time", value: pkg.estimatedDelivery },
          { label: "Status", value: "PENDING", style: { color: "#F59E0B" } },
          { label: "Distance", value: `${pkg.distance} km` },
        ].map((item) => (
          <div className="result-meta-item" key={item.label}>
            <div className="result-meta-label">{item.label}</div>
            <div className="result-meta-value" style={item.style}>
              {item.value}
            </div>
          </div>
        ))}
      </div>
    </div>
  );
}

function HowItWorksCard() {
  const steps = [
    [
      "Submit Package",
      "Fill in name, weight, distance and optional offer code",
    ],
    [
      "Offer Validation",
      "Offer Service validates your discount code against criteria",
    ],
    [
      "Cost Calculation",
      "Delivery Service computes cost using weight × distance model",
    ],
    ["Vehicle Assignment", "Vehicle Service assigns nearest available courier"],
  ];

  return (
    <div
      className="card"
      style={{ display: "flex", flexDirection: "column", gap: 16 }}
    >
      <div
        style={{
          fontWeight: 800,
          fontSize: 16,
          letterSpacing: "-0.3px",
          display: "flex",
          alignItems: "center",
          gap: 8,
        }}
      >
        <Icon name="truck" size={18} color="var(--rust)" /> How it works
      </div>
      {steps.map(([title, desc], i) => (
        <div key={i} style={{ display: "flex", gap: 14 }}>
          <div
            style={{
              width: 28,
              height: 28,
              background: "var(--cloud)",
              borderRadius: 6,
              display: "flex",
              alignItems: "center",
              justifyContent: "center",
              fontFamily: "Space Mono",
              fontSize: 12,
              fontWeight: 700,
              flexShrink: 0,
            }}
          >
            {i + 1}
          </div>
          <div>
            <div style={{ fontWeight: 700, fontSize: 13 }}>{title}</div>
            <div style={{ fontSize: 12, color: "var(--silver)", marginTop: 2 }}>
              {desc}
            </div>
          </div>
        </div>
      ))}
    </div>
  );
}
