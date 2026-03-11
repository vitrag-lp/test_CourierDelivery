using SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace VehicleService.Domain.Events
{
    public sealed class VehicleAssignmentForcedReleaseEvent(
     Guid id, string reg, Guid packageId, string reason) : DomainEvent
    {
        public Guid VehicleId { get; } = id;
        public string RegistrationNumber { get; } = reg;
        public Guid PackageId { get; } = packageId;
        public string Reason { get; } = reason;
    }
}
