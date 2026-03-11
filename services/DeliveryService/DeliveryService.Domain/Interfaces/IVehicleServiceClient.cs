using DeliveryService.Domain.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Domain.Interfaces
{
    public interface IVehicleServiceClient
    {
        Task<IReadOnlyList<AvailableVehicle>> GetAvailableVehiclesAsync(
        CancellationToken ct = default);
    }
}
