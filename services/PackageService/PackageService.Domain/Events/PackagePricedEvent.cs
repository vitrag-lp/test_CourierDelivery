using SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Domain.Events
{

    public sealed class PackagePricedEvent : DomainEvent
    {
        public Guid PackageId { get; }
        public string TrackingNumber { get; }
        public decimal DeliveryCost { get; }
        public decimal FinalCost { get; }
        public PackagePricedEvent(Guid id, string tn, decimal cost, decimal final)
        { PackageId = id; TrackingNumber = tn; DeliveryCost = cost; FinalCost = final; }
    }
}
