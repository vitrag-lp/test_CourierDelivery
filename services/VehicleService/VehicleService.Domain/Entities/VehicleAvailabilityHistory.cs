using SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;
using VehicleService.Domain.Enums;

namespace VehicleService.Domain.Entities
{
    public class VehicleAvailabilityHistory : BaseEntity
    {
        public Guid VehicleId { get; private set; }
        public VehicleStatus Status { get; private set; }
        public string Reason { get; private set; } = string.Empty;
        public DateTime ChangedAt { get; private set; }

        private VehicleAvailabilityHistory() { }

        internal static VehicleAvailabilityHistory Record(
            Guid vehicleId, VehicleStatus status, string reason) =>
            new()
            {
                VehicleId = vehicleId,
                Status = status,
                Reason = reason,
                ChangedAt = DateTime.UtcNow
            };
    }
}
