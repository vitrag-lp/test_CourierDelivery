using OfferService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OfferService.Domain.Interfaces
{
    public interface IOfferRepository
    {
        Task<Offer?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task<Offer?> GetByCodeAsync(string code, CancellationToken ct = default);
        Task<(IEnumerable<Offer> Items, int TotalCount)> GetPagedAsync(
            int page, int size, bool? activeOnly, string? search, CancellationToken ct = default); 
    }
}
