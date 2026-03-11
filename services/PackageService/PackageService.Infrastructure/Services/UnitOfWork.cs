using PackageService.Domain.Entities;
using PackageService.Domain.Interfaces;
using PackageService.Infrastructure.Data;
using PackageService.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Infrastructure.Services
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly PackageDbContext db;
        private IPackageRepository? _packages;


        public UnitOfWork(PackageDbContext _db)
        {
            db = _db;
        }

        public IPackageRepository Packages =>
        _packages ??= new PackageRepository(db);

        public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
            db.SaveChangesAsync(ct);

        public void Dispose() => db.Dispose();
    }
}
