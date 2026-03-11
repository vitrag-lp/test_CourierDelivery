using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Domain.ValueObjects
{
    public sealed class DeliveryScheduleResult
    {
        public Guid? AssignedVehicleId { get; }
        public string? AssignedVehicleName { get; }
        public decimal? VehicleMaxSpeed { get; }   // km/h
        public decimal? VehicleMaxWeight { get; }   // kg
        public decimal Distance { get; }
        public double? EstimatedHours { get; }
        public DateTime? EstimatedDelivery { get; }
        public bool IsScheduled { get; }
        public string Message { get; }

        private DeliveryScheduleResult(
            Guid? vehicleId, string? vehicleName,
            decimal? maxSpeed, decimal? maxWeight,
            decimal distance, DateTime? estimatedDelivery,
            bool isScheduled, string message)
        {
            AssignedVehicleId = vehicleId;
            AssignedVehicleName = vehicleName;
            VehicleMaxSpeed = maxSpeed;
            VehicleMaxWeight = maxWeight;
            Distance = distance;
            EstimatedDelivery = estimatedDelivery;
            IsScheduled = isScheduled;
            Message = message;

            if (maxSpeed.HasValue && maxSpeed > 0)
                EstimatedHours = (double)(distance / maxSpeed.Value);
        }

        public static DeliveryScheduleResult Scheduled(
            Guid vehicleId, string vehicleName,
            decimal maxSpeed, decimal maxWeight,
            decimal distance, DateTime estimatedDelivery) =>
            new(vehicleId, vehicleName, maxSpeed, maxWeight,
                distance, estimatedDelivery, true,
                $"Assigned to vehicle '{vehicleName}'. ETA: {estimatedDelivery:yyyy-MM-dd HH:mm} UTC");

        public static DeliveryScheduleResult NoVehicleAvailable(decimal distance) =>
            new(null, null, null, null, distance, null, false,
                "No available vehicle found that can carry this package. Schedule manually.");
    }

}
