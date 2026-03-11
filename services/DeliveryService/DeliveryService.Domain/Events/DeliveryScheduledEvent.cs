using SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Domain.Events
{
    public sealed class DeliveryScheduledEvent(
     Guid deliveryId, Guid packageId,
     Guid vehicleId, string vehicleName, DateTime estimatedDelivery) : DomainEvent
    {
        public Guid DeliveryId { get; } = deliveryId;
        public Guid PackageId { get; } = packageId;
        public Guid VehicleId { get; } = vehicleId;
        public string VehicleName { get; } = vehicleName;
        public DateTime EstimatedDelivery { get; } = estimatedDelivery;
    }
}
