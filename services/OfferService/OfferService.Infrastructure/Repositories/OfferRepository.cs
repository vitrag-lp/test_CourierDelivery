using OfferService.Domain.Entities;
using OfferService.Domain.Interfaces;
using OfferService.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;


namespace OfferService.Infrastructure.Repositories
{
    public class OfferRepository(OfferDbContext db) : IOfferRepository
    {
        public Task<Offer?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
            db.Offers.FirstOrDefaultAsync(o => o.Id == id, ct);

        public Task<Offer?> GetByCodeAsync(string code, CancellationToken ct = default) =>
            db.Offers.FirstOrDefaultAsync(o => o.Code == code.ToUpperInvariant(), ct);
 
        public async Task<(IEnumerable<Offer> Items, int TotalCount)> GetPagedAsync(
            int page, int size, bool? activeOnly, string? search, CancellationToken ct = default)
        {
            var q = db.Offers.AsQueryable();

            if (activeOnly == true) q = q.Where(o => o.IsActive);
            if (activeOnly == false) q = q.Where(o => !o.IsActive);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var t = search.Trim().ToLower();
                q = q.Where(o =>
                    o.Code.ToLower().Contains(t) ||
                    o.Name.ToLower().Contains(t) ||
                    o.Description.ToLower().Contains(t));
            }

            var total = await q.CountAsync(ct);
            var items = await q.OrderBy(o => o.Code)
                               .Skip((page - 1) * size)
                               .Take(size)
                               .ToListAsync(ct);

            return (items, total);
        }
    }
}
