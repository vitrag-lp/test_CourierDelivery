using Common.Exceptions;
using Microsoft.Extensions.Logging;
using PackageService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace PackageService.Infrastructure.Services
{
    public class OfferServiceClient(
        HttpClient httpClient,
        ILogger<OfferServiceClient> logger)
        : IOfferServiceClient
    {
        private static readonly JsonSerializerOptions JsonOpts =
            new() { PropertyNameCaseInsensitive = true };

        public async Task<decimal> ValidateOfferAsync(
            string offerCode, decimal weight, decimal distance,
            CancellationToken ct = default)
        {
            var payload = new
            {
                offerCode,
                weight,
                distance
            };
 
            HttpResponseMessage response;
            try
            {
                response = await httpClient.PostAsJsonAsync("/api/offers/validate", payload, ct);
            }
            catch (HttpRequestException ex)
            {
                logger.LogWarning(ex, "Offer Service unreachable — applying 0% discount");
                return 0m; // graceful degradation: no discount when service is down
            }

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Offer Service returned {Status} for code '{Code}' — applying 0% discount",
                    (int)response.StatusCode, offerCode);
                return 0m;
            }
            string j = await response.Content.ReadAsStringAsync(ct);
            var result = JsonSerializer.Deserialize<OfferValidationResponse>(j); 
            if (result is null)
                throw new ExternalServiceException("OfferService", "Null response body from /api/offers/validate.");
             
            return result.isValid ? result.discountPercent : 0m;
        }

        private record OfferValidationResponse(
            bool isValid,
            decimal discountPercent,
            string? message
        );
    }
}
