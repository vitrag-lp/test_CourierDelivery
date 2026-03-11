using Microsoft.EntityFrameworkCore;
using PackageService.Domain.Entities;
using PackageService.Domain.Enums;
using PackageService.Domain.Interfaces;
using PackageService.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Infrastructure.Repositories
{
    public class PackageRepository : IPackageRepository
    {
        private readonly PackageDbContext db;
        public PackageRepository(PackageDbContext _db)
        {
            db = _db;
        }

        public async Task<Package?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            var data = await db.Packages
              .Include(p => p.StatusHistory.OrderByDescending(h => h.ChangedAt))
              .FirstOrDefaultAsync(p => p.Id == id, ct);
            return data;
        }

        public Task<Package?> GetByTrackingNumberAsync(string tn, CancellationToken ct = default) =>
            db.Packages
              .Include(p => p.StatusHistory.OrderByDescending(h => h.ChangedAt))
              .FirstOrDefaultAsync(p => p.TrackingNumber == tn, ct);

        public async Task<(IEnumerable<Package> Items, int TotalCount)> GetPagedAsync(
            int page, int size, PackageStatus? status, string? search, CancellationToken ct = default)
        {
            var q = db.Packages.AsQueryable();

            if (status.HasValue)
                q = q.Where(p => p.Status == status.Value);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var t = search.Trim().ToLower();
                q = q.Where(p =>
                    p.Name.ToLower().Contains(t) ||
                    p.TrackingNumber.ToLower().Contains(t) ||
                    p.SenderName.ToLower().Contains(t) ||
                    p.RecipientName.ToLower().Contains(t));
            }

            var total = await q.CountAsync(ct);
            var items = await q.OrderByDescending(p => p.CreatedAt)
                               .Skip((page - 1) * size)
                               .Take(size)
                               .ToListAsync(ct);

            return (items, total);
        }

        public async Task AddAsync(Package package, CancellationToken ct = default) =>
            await db.Packages.AddAsync(package, ct);

        public void Update(Package package) => db.Packages.Update(package);
        public void Remove(Package package) => db.Packages.Remove(package);
    }
}
