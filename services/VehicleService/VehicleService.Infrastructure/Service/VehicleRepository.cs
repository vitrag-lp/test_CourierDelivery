using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using VehicleService.Domain.Entities;
using VehicleService.Domain.Enums;
using VehicleService.Domain.Interfaces;
using VehicleService.Infrastructure.Data;

namespace VehicleService.Infrastructure.Service
{
    public class VehicleRepository(VehicleDbContext db) : IVehicleRepository
    {
        private IQueryable<Vehicle> WithHistory =>
            db.Vehicles.Include(v => v.History.OrderBy(h => h.ChangedAt));

        public Task<Vehicle?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
            WithHistory.FirstOrDefaultAsync(v => v.Id == id, ct);

        public Task<Vehicle?> GetByRegistrationAsync(string reg, CancellationToken ct = default) =>
            WithHistory.FirstOrDefaultAsync(
                v => v.RegistrationNumber == reg.ToUpperInvariant(), ct);

        public Task<bool> RegistrationExistsAsync(string reg, CancellationToken ct = default) =>
            db.Vehicles.AnyAsync(v => v.RegistrationNumber == reg.ToUpperInvariant(), ct);

        public async Task<IReadOnlyList<Vehicle>> GetAvailableAsync(CancellationToken ct = default) =>
            await db.Vehicles
                .Where(v => v.Status == VehicleStatus.Available)
                .OrderByDescending(v => v.MaxCarriableWeight)   // heaviest first (scheduler uses it)
                .ToListAsync(ct);

        public async Task<(IEnumerable<Vehicle> Items, int TotalCount)> GetPagedAsync(
            int page, int size,
            VehicleStatus? status,
            VehicleType? type,
            string? search,
            CancellationToken ct = default)
        {
            var q = db.Vehicles.AsQueryable();

            if (status.HasValue) q = q.Where(v => v.Status == status.Value);
            if (type.HasValue) q = q.Where(v => v.Type == type.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var t = search.Trim().ToLower();
                q = q.Where(v =>
                    v.RegistrationNumber.ToLower().Contains(t) ||
                    v.Name.ToLower().Contains(t));
            }

            var total = await q.CountAsync(ct);
            var items = await q
                .OrderBy(v => v.RegistrationNumber)
                .Skip((page - 1) * size)
                .Take(size)
                .ToListAsync(ct);

            return (items, total);
        }

        public async Task AddAsync(Vehicle vehicle, CancellationToken ct = default) =>
            await db.Vehicles.AddAsync(vehicle, ct);

        public void Update(Vehicle vehicle) => db.Vehicles.Update(vehicle);
        public void Remove(Vehicle vehicle) => db.Vehicles.Remove(vehicle);
    }

}
