using DeliveryService.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace DeliveryService.Domain.Services
{
    public class VehicleServiceClient(
      HttpClient httpClient,
      ILogger<VehicleServiceClient> logger)
      : IVehicleServiceClient
    {
        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public async Task<IReadOnlyList<AvailableVehicle>> GetAvailableVehiclesAsync(
            CancellationToken ct = default)
        {
            HttpResponseMessage response;
            try
            {
                response = await httpClient.GetAsync("/api/vehicles/available", ct);
            }
            catch (HttpRequestException ex)
            {
                logger.LogWarning(ex,
                    "Vehicle Service is unreachable — returning empty vehicle list (graceful degradation)");
                return Array.Empty<AvailableVehicle>();
            }
            catch (TaskCanceledException ex) when (!ct.IsCancellationRequested)
            {
                logger.LogWarning(ex,
                    "Vehicle Service request timed out — returning empty vehicle list");
                return Array.Empty<AvailableVehicle>();
            }

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning(
                    "Vehicle Service returned HTTP {Status} — returning empty vehicle list",
                    (int)response.StatusCode);
                return Array.Empty<AvailableVehicle>();
            }

            var vehicles = await response.Content
                .ReadFromJsonAsync<List<VehicleResponse>>(JsonOpts, ct);

            if (vehicles is null || vehicles.Count == 0)
            {
                return Array.Empty<AvailableVehicle>();
            }

            // Map to domain AvailableVehicle record
            var result = vehicles
                .Where(v => v.maxSpeed > 0 && v.maxCarriableWeight > 0)
                .Select(v => new AvailableVehicle(
                    v.id,
                    v.name,
                    v.maxSpeed,
                    v.maxCarriableWeight))
                .ToList()
                .AsReadOnly();

            return result;
        }

        private sealed record VehicleResponse(
            Guid id,
            string name,
            decimal maxSpeed,
            decimal maxCarriableWeight,
            bool isAvailable
        );
    }
}
