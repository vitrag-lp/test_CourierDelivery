using Common.Extensions;
using SharedKernel;
using VehicleService.Domain.Enums;
using VehicleService.Domain.Events;

namespace VehicleService.Domain.Entities
{
    public class Vehicle : BaseEntity
    {
        // ── Identity & specs ───────────────────────────────────────────────────────
        public string RegistrationNumber { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public VehicleType Type { get; private set; }
        public decimal MaxSpeed { get; private set; }   // km/h
        public decimal MaxCarriableWeight { get; private set; }   // kg

        // ── Status & assignment ────────────────────────────────────────────────────
        public VehicleStatus Status { get; private set; } = VehicleStatus.Available;
        public Guid? CurrentPackageId { get; private set; }   // assigned package
        public DateTime? AssignedAt { get; private set; }
        public DateTime? ExpectedFreeAt { get; private set; }   // ETA when it returns
        public string? Notes { get; private set; }

        // ── Computed ───────────────────────────────────────────────────────────────
        public bool IsAvailable => Status == VehicleStatus.Available && !IsDeleted;

        // ── Domain events ──────────────────────────────────────────────────────────
        private readonly List<DomainEvent> _domainEvents = new();
        public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();
        public void ClearDomainEvents() => _domainEvents.Clear();

        // ── Availability history ───────────────────────────────────────────────────
        private readonly List<VehicleAvailabilityHistory> _history = new();
        public IReadOnlyCollection<VehicleAvailabilityHistory> History => _history.AsReadOnly();

        private Vehicle() { }   // EF Core

        // ── Factory ────────────────────────────────────────────────────────────────
        public static Vehicle Create(
            string registrationNumber,
            string name,
            VehicleType type,
            decimal maxSpeed,
            decimal maxCarriableWeight,
            string? notes = null)
        {
            ValidateSpecs(registrationNumber, name, maxSpeed, maxCarriableWeight);

            var vehicle = new Vehicle
            {
                RegistrationNumber = registrationNumber.Trim().ToUpperInvariant(),
                Name = name.Trim(),
                Type = type,
                MaxSpeed = maxSpeed,
                MaxCarriableWeight = maxCarriableWeight,
                Status = VehicleStatus.Available,
                Notes = notes?.Trim()
            };

            vehicle._history.Add(VehicleAvailabilityHistory.Record(
                vehicle.Id, VehicleStatus.Available, "Vehicle registered."));
            vehicle._domainEvents.Add(new VehicleCreatedEvent(vehicle.Id, vehicle.RegistrationNumber));
            return vehicle;
        }

        // ── Update specs ──────────────────────────────────────────────────────────
        public void UpdateSpecs(
            string name,
            decimal maxSpeed,
            decimal maxCarriableWeight,
            string? notes)
        {
            if (Status == VehicleStatus.Retired)
                throw new VehicleDomainException("Cannot update a retired vehicle.");

            ValidateSpecs(RegistrationNumber, name, maxSpeed, maxCarriableWeight);

            Name = name.Trim();
            MaxSpeed = maxSpeed;
            MaxCarriableWeight = maxCarriableWeight;
            Notes = notes?.Trim();
            MarkUpdated();
            _domainEvents.Add(new VehicleUpdatedEvent(Id, RegistrationNumber));
        }

        // ── Assign to a package ───────────────────────────────────────────────────
        public void AssignTo(Guid packageId, decimal packageWeight, DateTime? expectedFreeAt = null)
        {
            if (!IsAvailable)
                throw new VehicleDomainException(
                    $"Vehicle '{RegistrationNumber}' is not available (Status: {Status}).");

            if (packageWeight > MaxCarriableWeight)
                throw new VehicleDomainException(
                    $"Package weight {packageWeight} kg exceeds vehicle capacity " +
                    $"{MaxCarriableWeight} kg for '{RegistrationNumber}'.");

            Status = VehicleStatus.Assigned;
            CurrentPackageId = packageId;
            AssignedAt = DateTime.UtcNow;
            ExpectedFreeAt = expectedFreeAt;
            MarkUpdated();

            _history.Add(VehicleAvailabilityHistory.Record(
                Id, VehicleStatus.Assigned,
                $"Assigned to package {packageId}."));
            _domainEvents.Add(new VehicleAssignedEvent(Id, RegistrationNumber, packageId));
        }

        // ── Release (package delivered / returned) ────────────────────────────────
        public void Release(string reason = "Package delivery completed.")
        {
            if (Status != VehicleStatus.Assigned)
                throw new VehicleDomainException(
                    $"Cannot release vehicle '{RegistrationNumber}' — it is not currently assigned.");

            Status = VehicleStatus.Available;
            CurrentPackageId = null;
            AssignedAt = null;
            ExpectedFreeAt = null;
            MarkUpdated();

            _history.Add(VehicleAvailabilityHistory.Record(
                Id, VehicleStatus.Available, reason));
            _domainEvents.Add(new VehicleReleasedEvent(Id, RegistrationNumber));
        }
        
        // ── Retire ────────────────────────────────────────────────────────────────
        public void Retire(string reason)
        {
            if (Status == VehicleStatus.Retired)
                throw new VehicleDomainException($"Vehicle '{RegistrationNumber}' is already retired.");

            Status = VehicleStatus.Retired;
            MarkUpdated();

            _history.Add(VehicleAvailabilityHistory.Record(
                Id, VehicleStatus.Retired, $"Vehicle retired. Reason: {reason}"));
            _domainEvents.Add(new VehicleRetiredEvent(Id, RegistrationNumber, reason));
        }

        // ── Validation ────────────────────────────────────────────────────────────
        private static void ValidateSpecs(
            string regNum, string name, decimal maxSpeed, decimal maxCarriableWeight)
        {
            if (string.IsNullOrWhiteSpace(regNum))
                throw new VehicleDomainException("Registration number is required.");
            if (string.IsNullOrWhiteSpace(name))
                throw new VehicleDomainException("Vehicle name is required.");
            if (maxSpeed <= 0)
                throw new VehicleDomainException("MaxSpeed must be greater than 0.");
            if (maxCarriableWeight <= 0)
                throw new VehicleDomainException("MaxCarriableWeight must be greater than 0.");
        }
    }
}
