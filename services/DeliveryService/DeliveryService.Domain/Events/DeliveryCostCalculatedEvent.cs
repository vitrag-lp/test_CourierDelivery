using SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Domain.Events
{
    public sealed class DeliveryCostCalculatedEvent(
    Guid deliveryId, Guid packageId, decimal totalCost, string currency) : DomainEvent
    {
        public Guid DeliveryId { get; } = deliveryId;
        public Guid PackageId { get; } = packageId;
        public decimal TotalCost { get; } = totalCost;
        public string Currency { get; } = currency;
    }
}
