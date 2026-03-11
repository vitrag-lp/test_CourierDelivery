using System;
using System.Collections.Generic;
using System.Text;

namespace VehicleService.Domain.Interfaces
{
    public interface IUnitOfWork
    {
        IVehicleRepository Vehicles { get; }
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
