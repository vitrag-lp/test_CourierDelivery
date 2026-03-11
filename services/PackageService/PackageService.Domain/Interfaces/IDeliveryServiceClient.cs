using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Domain.Interfaces
{
    public interface IDeliveryServiceClient
    {
        Task<DeliveryCostResult> CalculateDeliveryCostAsync(
            Guid packageId, decimal weight, decimal distance, decimal baseDeliveryCost,
            CancellationToken ct = default);
        
        Task<DeliveryScheduleResult> ScheduleDeliveryAsync(
            Guid packageId, decimal weight, decimal distance,
            CancellationToken ct = default);
    }
    public record DeliveryCostResult(decimal Cost, string Currency = "INR");
    public record DeliveryScheduleResult(DateTime? EstimatedDelivery, string? AssignedVehicleId);

}



