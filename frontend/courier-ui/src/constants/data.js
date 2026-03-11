export const MOCK_PACKAGES = [
  { id: "PKG-001", name: "Electronics Bundle", weight: 4.2, distance: 120, offerCode: "OFR001", status: "DELIVERED", createdAt: "2026-03-01", deliveryCost: 87.5, discount: 10, estimatedTime: "3.2 hrs" },
  { id: "PKG-002", name: "Fragile Glassware", weight: 2.1, distance: 55, offerCode: "", status: "IN_TRANSIT", createdAt: "2026-03-04", deliveryCost: 43.0, discount: 0, estimatedTime: "1.8 hrs" },
  { id: "PKG-003", name: "Heavy Machinery Part", weight: 18.5, distance: 300, offerCode: "OFR002", status: "SCHEDULED", createdAt: "2026-03-06", deliveryCost: 220.0, discount: 15, estimatedTime: "8.5 hrs" },
  { id: "PKG-004", name: "Medical Supplies", weight: 1.0, distance: 30, offerCode: "OFR003", status: "PENDING", createdAt: "2026-03-07", deliveryCost: 22.0, discount: 5, estimatedTime: "0.9 hrs" },
];

export const MOCK_OFFERS = ["OFR001", "OFR002", "OFR003", "SAVE20"];

export const STATUS_META = {
  PENDING:    { color: "#F59E0B", bg: "#FEF3C7", label: "Pending" },
  SCHEDULED:  { color: "#3B82F6", bg: "#DBEAFE", label: "Scheduled" },
  IN_TRANSIT: { color: "#8B5CF6", bg: "#EDE9FE", label: "In Transit" },
  DELIVERED:  { color: "#10B981", bg: "#D1FAE5", label: "Delivered" },
};

export const NAV_ITEMS = [
  { id: "home",   label: "Dashboard",    iconKey: "home" },
  { id: "create", label: "New Package",  iconKey: "plus" },
  { id: "list",   label: "All Packages", iconKey: "list" },
];
