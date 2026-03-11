using SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace VehicleService.Domain.Events
{
    public sealed class VehicleAssignedEvent(Guid id, string reg, Guid packageId) : DomainEvent
    {
        public Guid VehicleId { get; } = id;
        public string RegistrationNumber { get; } = reg;
        public Guid PackageId { get; } = packageId;
    }
}
