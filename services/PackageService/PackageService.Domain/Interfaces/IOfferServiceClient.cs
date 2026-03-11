using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Domain.Interfaces
{
    public interface IOfferServiceClient
    {
        Task<decimal> ValidateOfferAsync(
            string offerCode, decimal weight, decimal distance,
            CancellationToken ct = default);
    }
}
