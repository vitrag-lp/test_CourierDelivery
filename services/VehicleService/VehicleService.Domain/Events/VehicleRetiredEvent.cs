using SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace VehicleService.Domain.Events
{
    public sealed class VehicleRetiredEvent(Guid id, string reg, string reason) : DomainEvent
    {
        public Guid VehicleId { get; } = id;
        public string RegistrationNumber { get; } = reg;
        public string Reason { get; } = reason;
    }

}
