using PackageService.Domain.Entities;
using PackageService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Domain.Interfaces
{
    public interface IPackageRepository
    {
        Task<Package?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<Package?> GetByTrackingNumberAsync(string trackingNumber, CancellationToken ct = default);
        Task<(IEnumerable<Package> Items, int TotalCount)> GetPagedAsync(
            int page, int size, PackageStatus? status, string? search, CancellationToken ct = default);
        Task AddAsync(Package package, CancellationToken ct = default);
        void Update(Package package);
        void Remove(Package package);
    }
}
