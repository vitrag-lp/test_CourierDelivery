using Common.Extensions;
using DeliveryService.Domain.Enums;
using DeliveryService.Domain.Events;
using DeliveryService.Domain.ValueObjects;
using SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Domain.Entities
{
    public class DeliveryRecord : BaseEntity
    {
        public Guid PackageId { get; private set; }   
        public decimal Weight { get; private set; }   
        public decimal Distance { get; private set; }   

        public decimal BaseDeliveryCost { get; private set; }
        public decimal WeightCharge { get; private set; }
        public decimal DistanceCharge { get; private set; }
        public decimal TotalCost { get; private set; }
        public string Currency { get; private set; } = "INR";

        public Guid? AssignedVehicleId { get; private set; }
        public string? AssignedVehicleName { get; private set; }
        public decimal? VehicleMaxSpeed { get; private set; }
        public double? EstimatedHours { get; private set; }
        public DateTime? EstimatedDelivery { get; private set; }
        public bool IsScheduled { get; private set; }
        public string? ScheduleMessage { get; private set; }

        public DeliveryStatus Status { get; private set; } = DeliveryStatus.Calculated;

        private readonly List<DomainEvent> _domainEvents = new();
        public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();
        public void ClearDomainEvents() => _domainEvents.Clear();

        private DeliveryRecord() { }   // EF Core

        public static DeliveryRecord CreateFromCost(
            Guid packageId,
            DeliveryCostResult cost)
        {
            var record = new DeliveryRecord
            {
                PackageId = packageId,
                Weight = cost.Weight,
                Distance = cost.Distance,
                BaseDeliveryCost = cost.BaseDeliveryCost,
                WeightCharge = cost.WeightCharge,
                DistanceCharge = cost.DistanceCharge,
                TotalCost = cost.TotalCost,
                Currency = cost.Currency,
                Status = DeliveryStatus.Calculated
            };
            record._domainEvents.Add(new DeliveryCostCalculatedEvent(
                record.Id, packageId, cost.TotalCost, cost.Currency));
            return record;
        }

        // ── Apply schedule ────────────────────────────────────────────────────────
        public void ApplySchedule(DeliveryScheduleResult schedule)
        {
            AssignedVehicleId = schedule.AssignedVehicleId;
            AssignedVehicleName = schedule.AssignedVehicleName;
            VehicleMaxSpeed = schedule.VehicleMaxSpeed;
            EstimatedHours = schedule.EstimatedHours;
            EstimatedDelivery = schedule.EstimatedDelivery;
            IsScheduled = schedule.IsScheduled;
            ScheduleMessage = schedule.Message;
            Status = schedule.IsScheduled
                                    ? DeliveryStatus.Scheduled
                                    : DeliveryStatus.PendingVehicle;
            MarkUpdated();

            if (schedule.IsScheduled)
                _domainEvents.Add(new DeliveryScheduledEvent(
                    Id, PackageId,
                    schedule.AssignedVehicleId!.Value,
                    schedule.AssignedVehicleName!,
                    schedule.EstimatedDelivery!.Value));
        }

        // ── Status transitions ────────────────────────────────────────────────────
        public void MarkDispatched()
        {
            if (Status != DeliveryStatus.Scheduled)
                throw new DeliveryDomainException($"Cannot dispatch a delivery in '{Status}' status.");
            Status = DeliveryStatus.Dispatched;
            MarkUpdated();
        }

        public void MarkDelivered()
        {
            if (Status != DeliveryStatus.Dispatched)
                throw new DeliveryDomainException($"Cannot complete a delivery in '{Status}' status.");
            Status = DeliveryStatus.Delivered;
            MarkUpdated();
            _domainEvents.Add(new DeliveryCompletedEvent(Id, PackageId, DateTime.UtcNow));
        }

        public void MarkFailed(string reason)
        {
            if (Status == DeliveryStatus.Delivered)
                throw new DeliveryDomainException("Cannot fail an already delivered record.");
            Status = DeliveryStatus.Failed;
            ScheduleMessage = reason;
            MarkUpdated();
        }
    }
}
