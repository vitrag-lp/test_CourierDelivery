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

    public class DeliveryServiceClient(
        HttpClient httpClient,
        ILogger<DeliveryServiceClient> logger)
        : IDeliveryServiceClient
    {
        private static readonly JsonSerializerOptions JsonOpts =
            new() { PropertyNameCaseInsensitive = true };

        public async Task<DeliveryCostResult> CalculateDeliveryCostAsync(
            Guid packageId, decimal weight, decimal distance, decimal baseDeliveryCost,
            CancellationToken ct = default)
        {
            var payload = new { packageId, weight, distance, baseDeliveryCost };

            HttpResponseMessage response;
            try
            {
                response = await httpClient.PostAsJsonAsync("/api/delivery/calculate", payload);
            }
            catch (HttpRequestException ex)
            {
                logger.LogWarning(ex, "Delivery Service unreachable — using base cost as fallback");
                return new DeliveryCostResult(baseDeliveryCost);
            }

            if (!response.IsSuccessStatusCode)
                throw new ExternalServiceException("DeliveryService",
                    $"POST /api/delivery/calculate returned HTTP {(int)response.StatusCode}.");
            
            string j = await response.Content.ReadAsStringAsync(ct);
            var result = JsonSerializer.Deserialize<DeliveryCostResponse>(j);
            if (result is null)
                throw new ExternalServiceException("DeliveryService", "Null response from /api/delivery/calculate.");

            return new DeliveryCostResult(result.cost, result.currency ?? "INR");
        }

        public async Task<DeliveryScheduleResult> ScheduleDeliveryAsync(
            Guid packageId, decimal weight, decimal distance,
            CancellationToken ct = default)
        {
            var payload = new { packageId, weight, distance };

            HttpResponseMessage response;
            try
            {
                response = await httpClient.PostAsJsonAsync("/api/delivery/schedule", payload);
            }
            catch (HttpRequestException ex)
            {
                logger.LogWarning(ex, "Delivery Service unreachable — schedule will be set later");
                return new DeliveryScheduleResult(null, null);
            }

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("Delivery Service schedule returned {Status}", (int)response.StatusCode);
                return new DeliveryScheduleResult(null, null); // non-fatal
            }
            string j = await response.Content.ReadAsStringAsync(ct);
            var result = JsonSerializer.Deserialize<DeliveryScheduleResponse>(j);
            if (result is null)
                throw new ExternalServiceException("DeliveryService", "Null response from /api/delivery/schedule.");

            return new DeliveryScheduleResult(result.estimatedDelivery, result.assignedVehicleId);
        }

        private record DeliveryCostResponse(
            decimal cost,
            string? currency,
            string? message
        );

        private record DeliveryScheduleResponse(
            DateTime? estimatedDelivery,
            string? assignedVehicleId,
            string? message
        );
    }
}
