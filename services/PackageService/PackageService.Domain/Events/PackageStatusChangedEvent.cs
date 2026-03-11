using PackageService.Domain.Enums;
using SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Domain.Events
{
    public class PackageStatusChangedEvent : DomainEvent
    {
        public Guid PackageId { get; }
        public string TrackingNumber { get; }
        public PackageStatus NewStatus { get; }
        public PackageStatusChangedEvent(Guid packageId, string trackingNumber, PackageStatus newStatus)
        {
            PackageId = packageId;
            TrackingNumber = trackingNumber;
            NewStatus = newStatus;
        }
    }
}
