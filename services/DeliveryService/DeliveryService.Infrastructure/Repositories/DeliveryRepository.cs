using DeliveryService.Domain.Entities;
using DeliveryService.Domain.Enums;
using DeliveryService.Domain.Interfaces;
using DeliveryService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeliveryService.Infrastructure.Repositories
{
    public class DeliveryRepository(DeliveryDbContext db) : IDeliveryRepository
    {
        public Task<DeliveryRecord?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
            db.DeliveryRecords.FirstOrDefaultAsync(r => r.Id == id, ct);

        public Task<DeliveryRecord?> GetByPackageIdAsync(Guid packageId, CancellationToken ct = default) =>
            db.DeliveryRecords
              .OrderByDescending(r => r.CreatedAt)   // latest calculation wins
              .FirstOrDefaultAsync(r => r.PackageId == packageId, ct);

        public async Task<(IEnumerable<DeliveryRecord> Items, int TotalCount)> GetPagedAsync(
            int page, int size,
            DeliveryStatus? status, Guid? vehicleId,
            CancellationToken ct = default)
        {
            var q = db.DeliveryRecords.AsQueryable();

            if (status.HasValue)
                q = q.Where(r => r.Status == status.Value);

            if (vehicleId.HasValue)
                q = q.Where(r => r.AssignedVehicleId == vehicleId.Value);

            var total = await q.CountAsync(ct);
            var items = await q
                .OrderByDescending(r => r.CreatedAt)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(ct);

            return (items, total);
        }

        public async Task AddAsync(DeliveryRecord record, CancellationToken ct = default) =>
            await db.DeliveryRecords.AddAsync(record, ct);

        public void Update(DeliveryRecord record) => db.DeliveryRecords.Update(record);
    }
}
