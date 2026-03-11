using DeliveryService.Domain.Interfaces;
using DeliveryService.Infrastructure.Data;
using DeliveryService.Infrastructure.Repositories;
using DeliveryService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Infrastructure.Services
{

    public class UnitOfWork(DeliveryDbContext db) : IUnitOfWork, IDisposable
    {
        private IDeliveryRepository? _deliveries;

        public IDeliveryRepository Deliveries =>
            _deliveries ??= new DeliveryRepository(db);

        public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
            db.SaveChangesAsync(ct);

        public void Dispose() => db.Dispose();
    }
}
