using OfferService.Domain.Interfaces;
using OfferService.Infrastructure.Data;
using OfferService.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace OfferService.Infrastructure.Services
{
    public class UnitOfWork(OfferDbContext db) : IUnitOfWork, IDisposable
    {
        private IOfferRepository? _offers;

        public IOfferRepository Offers =>
            _offers ??= new OfferRepository(db);

        public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
            db.SaveChangesAsync(ct);

        public void Dispose() => db.Dispose();
    }
}
