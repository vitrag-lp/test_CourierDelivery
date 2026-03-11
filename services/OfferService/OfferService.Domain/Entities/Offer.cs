using Common.Extensions;
using OfferService.Domain.Events;
using SharedKernel;

namespace OfferService.Domain.Entities
{
    public class Offer : BaseEntity
    {
        public string Code { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;

        public decimal DiscountPercent { get; private set; }

        public decimal MinWeight { get; private set; }
        public decimal MaxWeight { get; private set; }

        public decimal MinDistance { get; private set; }
        public decimal MaxDistance { get; private set; }

        public DateTime ValidFrom { get; private set; }
        public DateTime? ValidTo { get; private set; }
        public bool IsActive { get; private set; }

        private readonly List<DomainEvent> _domainEvents = new();
        public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();
        public void ClearDomainEvents() => _domainEvents.Clear();

        private Offer() { } // EF Core

        public OfferValidationResult Validate(decimal weight, decimal distance)
        {
            var now = DateTime.UtcNow;

            if (!IsActive)
                return OfferValidationResult.Invalid(Code, "Offer is not active.");

            if (now < ValidFrom)
                return OfferValidationResult.Invalid(Code, $"Offer is not yet valid (starts {ValidFrom:yyyy-MM-dd}).");

            if (ValidTo.HasValue && now > ValidTo.Value)
                return OfferValidationResult.Invalid(Code, $"Offer expired on {ValidTo.Value:yyyy-MM-dd}.");

            if (weight < MinWeight || weight > MaxWeight)
                return OfferValidationResult.Invalid(Code,
                    $"Weight {weight} kg is outside the valid range [{MinWeight}–{MaxWeight}] kg.");

            if (distance < MinDistance || distance > MaxDistance)
                return OfferValidationResult.Invalid(Code,
                    $"Distance {distance} km is outside the valid range [{MinDistance}–{MaxDistance}] km.");

            return OfferValidationResult.Valid(Code, DiscountPercent);
        }
    }
}
