using System;
using System.Collections.Generic;
using System.Text;
using VehicleService.Domain.Interfaces;
using VehicleService.Infrastructure.Data;

namespace VehicleService.Infrastructure.Service
{
    public class UnitOfWork(VehicleDbContext db) : IUnitOfWork, IDisposable
    {
        private IVehicleRepository? _vehicles;

        public IVehicleRepository Vehicles =>
            _vehicles ??= new VehicleRepository(db);

        public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
            db.SaveChangesAsync(ct);

        public void Dispose() => db.Dispose();
    }
}
