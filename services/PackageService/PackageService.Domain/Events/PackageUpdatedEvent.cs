using SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Domain.Events
{
    public class PackageUpdatedEvent : DomainEvent
    {
        public Guid PackageId { get; }
        public string TrackingNumber { get; }
        public PackageUpdatedEvent(Guid packageId, string trackingNumber)
        {
            PackageId = packageId;
            TrackingNumber = trackingNumber;
        }
    }
}
