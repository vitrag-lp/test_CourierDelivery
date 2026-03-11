import client from "./client";

export async function createPackage(data) {
  const response = await client.post("/api/packages", {
    name: data.name,
    weight: data.weight,
    distance: data.distance,
    offerCode: data.offerCode || null,
    width: data.width,
    height: data.height,
    length: data.length,
    senderName: data.senderName,
    recipientName: data.recipientName,
    senderAddress: data.senderAddress,
    recipientAddress: data.recipientAddress,
    description: data.description,
  });
  return normalisePackage(response.data);
}

 
export async function fetchPackages() {
  const response = await client.get("/api/packages");
  return response.data.items.map(normalisePackage);
}

 
export async function fetchPackageById(id) {
  const response = await client.get(`/api/packages/${id}`);
  return normalisePackage(response.data);
}

 
export async function updatePackage(id, data) {
  const response = await client.put(`/api/packages/${id}`, data);
  return normalisePackage(response.data);
}
 
export async function deletePackage(id) {
  await client.delete(`/api/packages/${id}`);
}

export async function fetchOffers() {
  const response = await client.get("/api/offers");
  return response.data ?? [];
}

export async function validateOffer(data) {
  const response = await client.post("/api/offers/validate", data);
  return response.data;
}

export async function calculateDelivery(data) {
  const response = await client.post("/api/delivery/calculate", data);
  return response.data;
}

export async function scheduleDelivery(data) {
  const response = await client.post("/api/delivery/schedule", data);
  return response.data;
}

export async function fetchVehicles() {
  const response = await client.get("/api/vehicles");
  return response.data ?? [];
}

export async function fetchAvailableVehicles() {
  const response = await client.get("/api/vehicles/available");
  return response.data ?? [];
}

export async function createVehicle(data) {
  const response = await client.post("/api/vehicles", data);
  return response.data;
}

function mapStatus(status) {
  switch (status) {
    case 0:
      return "Pending";
    case 1:
      return "Processing";
    case 2:
      return "InTransit";
    case 3:
      return "OutForDelivery";
    case 4:
      return "Delivered";
    case 5:
      return "Returned";
    case 6:
      return "Cancelled";
    default:
      return "Pending";
  }
}
function normalisePackage(raw) {
  return {
    id: raw.id ?? raw.Id,
    name: raw.name ?? raw.Name ?? "",
    weight: raw?.weight ?? raw?.Weight ?? 0,
    distance: raw?.distance ?? raw?.Distance ?? 0,
    offerCode: raw?.offerCode ?? raw?.OfferCode ?? "",
    status: mapStatus(raw?.status ?? raw?.Status ?? 0).toLocaleUpperCase(),
    createdAt: (
      raw?.createdAt ??
      raw?.CreatedAt ??
      new Date().toISOString()
    ).slice(0, 10),
    deliveryCost: raw?.deliveryCost ?? raw?.DeliveryCost ?? 0,
    discount: raw?.discount ?? raw?.Discount ?? 0,
    estimatedDelivery:(
      raw?.estimatedDelivery ??
      raw?.EstimatedDelivery ??
      new Date().toISOString()
    ).slice(0, 10),
    estimatedTime: raw?.estimatedTime ?? raw?.EstimatedTime ?? "—",
  };
}
