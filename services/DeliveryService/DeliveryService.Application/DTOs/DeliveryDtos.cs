using DeliveryService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Application.DTOs
{
     
    public record DeliveryCostResponseDto(
        Guid DeliveryId,
        Guid PackageId,
        decimal BaseDeliveryCost,
        decimal Weight,
        decimal Distance,
        decimal WeightCharge,
        decimal DistanceCharge,
        decimal Cost,            
        string Currency,
        string Message
    );
     
    public record DeliveryScheduleResponseDto(
        Guid DeliveryId,
        Guid PackageId,
        bool IsScheduled,
        Guid? AssignedVehicleId,
        string? AssignedVehicleName,
        decimal? VehicleMaxSpeed,
        double? EstimatedHours,
        DateTime? EstimatedDelivery,
        string Message
    );

    public record DeliveryRecordDto(
        Guid Id,
        Guid PackageId,
        decimal Weight,
        decimal Distance,
        decimal BaseDeliveryCost,
        decimal WeightCharge,
        decimal DistanceCharge,
        decimal TotalCost,
        string Currency,
        Guid? AssignedVehicleId,
        string? AssignedVehicleName,
        decimal? VehicleMaxSpeed,
        double? EstimatedHours,
        DateTime? EstimatedDelivery,
        bool IsScheduled,
        string? ScheduleMessage,
        DeliveryStatus Status,
        // string StatusDisplay,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );

}
