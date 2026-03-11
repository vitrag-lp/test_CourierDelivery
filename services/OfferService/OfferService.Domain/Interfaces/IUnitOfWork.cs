using System;
using System.Collections.Generic;
using System.Text;

namespace OfferService.Domain.Interfaces
{
    public interface IUnitOfWork
    {
        IOfferRepository Offers { get; }
        Task<int> SaveChangesAsync(CancellationToken ct = default);
    }
}
