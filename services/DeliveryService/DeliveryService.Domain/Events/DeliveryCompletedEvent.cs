using SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Domain.Events
{
    public sealed class DeliveryCompletedEvent(
     Guid deliveryId, Guid packageId, DateTime deliveredAt) : DomainEvent
    {
        public Guid DeliveryId { get; } = deliveryId;
        public Guid PackageId { get; } = packageId;
        public DateTime DeliveredAt { get; } = deliveredAt;
    }
}
