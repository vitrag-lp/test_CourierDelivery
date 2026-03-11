using SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace VehicleService.Domain.Events
{
    public sealed class VehicleReleasedEvent(Guid id, string reg) : DomainEvent
    {
        public Guid VehicleId { get; } = id;
        public string RegistrationNumber { get; } = reg;
    }
}
