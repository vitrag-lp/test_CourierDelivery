using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Domain.Interfaces
{
    public interface IUnitOfWork
    {
        IPackageRepository Packages { get; }
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }

}
