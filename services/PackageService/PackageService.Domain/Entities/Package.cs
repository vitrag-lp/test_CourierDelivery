using Common.Exceptions;
using PackageService.Domain.Enums;
using PackageService.Domain.Events;
using SharedKernel;

namespace PackageService.Domain.Entities
{
    public class Package : BaseEntity
    {
        // ── Core identity ──────────────────────────────────────────────────────────
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public string TrackingNumber { get; private set; } = string.Empty;

        // ── Physical attributes ────────────────────────────────────────────────────
        public decimal Weight { get; private set; }       // kg
        public decimal Distance { get; private set; }     // km  (needed for offer validation & delivery cost)
        public decimal Length { get; private set; }
        public decimal Width { get; private set; }
        public decimal Height { get; private set; }

        // ── Parties ────────────────────────────────────────────────────────────────
        public string SenderName { get; private set; } = string.Empty;
        public string SenderAddress { get; private set; } = string.Empty;
        public string RecipientName { get; private set; } = string.Empty;
        public string RecipientAddress { get; private set; } = string.Empty;

        // ── Pricing ────────────────────────────────────────────────────────────────
        public decimal BaseDeliveryCost { get; private set; }
        public string? OfferCode { get; private set; }
        public decimal OfferDiscountPercent { get; private set; }   // filled from Offer Service
        public decimal DeliveryCost { get; private set; }           // filled from Delivery Service
        public decimal FinalCost => DeliveryCost - (DeliveryCost * OfferDiscountPercent / 100m);

        // ── Status & scheduling ────────────────────────────────────────────────────
        public PackageStatus Status { get; private set; } = PackageStatus.Pending;
        public DateTime? EstimatedDelivery { get; private set; }
        public DateTime? ActualDelivery { get; private set; }
        public string? Notes { get; private set; }

        // ── Status history ─────────────────────────────────────────────────────────
        private readonly List<PackageStatusHistory> _statusHistory = new();
        public IReadOnlyCollection<PackageStatusHistory> StatusHistory => _statusHistory.AsReadOnly();

        // ── Domain events (transient — not persisted) ──────────────────────────────
        private readonly List<DomainEvent> _domainEvents = new();
        public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();
        public void ClearDomainEvents() => _domainEvents.Clear();

        private Package() { } // EF Core

        // ── Factory ────────────────────────────────────────────────────────────────
        public static Package Create(
            string name,
            string description,
            decimal weight,
            decimal distance,
            decimal length,
            decimal width,
            decimal height,
            string senderName,
            string senderAddress,
            string recipientName,
            string recipientAddress,
            decimal baseDeliveryCost,
            string? offerCode = null,
            string? notes = null)
        {
            Validate(weight, distance, length, width, height, senderName, senderAddress, recipientName, recipientAddress);

            var pkg = new Package
            {
                Name = name.Trim(),
                Description = description.Trim(),
                TrackingNumber = GenerateTrackingNumber(),
                Weight = weight,
                Distance = distance,
                Length = length,
                Width = width,
                Height = height,
                SenderName = senderName.Trim(),
                SenderAddress = senderAddress.Trim(),
                RecipientName = recipientName.Trim(),
                RecipientAddress = recipientAddress.Trim(),
                BaseDeliveryCost = baseDeliveryCost,
                OfferCode = offerCode?.Trim().ToUpperInvariant(),
                Notes = notes?.Trim()
            };

            pkg._statusHistory.Add(PackageStatusHistory.Create(pkg.Id, PackageStatus.Pending, "Package created"));
            pkg._domainEvents.Add(new PackageCreatedEvent(pkg.Id, pkg.TrackingNumber));
            return pkg;
        }

        // ── Offer enrichment (called after HTTP round-trip to Offer Service) ───────
        public void ApplyOfferDiscount(decimal discountPercent)
        {
            if (discountPercent < 0 || discountPercent > 100)
                throw new PackageDomainException($"Invalid discount percent: {discountPercent}");
            OfferDiscountPercent = discountPercent;
            MarkUpdated();
        }

        // ── Delivery enrichment (called after HTTP round-trip to Delivery Service) ─
        public void ApplyDeliveryCost(decimal deliveryCost, DateTime? estimatedDelivery = null)
        {
            if (deliveryCost < 0)
                throw new PackageDomainException("Delivery cost cannot be negative.");
            DeliveryCost = deliveryCost;
            EstimatedDelivery = estimatedDelivery;
            MarkUpdated();
            _domainEvents.Add(new PackagePricedEvent(Id, TrackingNumber, deliveryCost, FinalCost));
        }

        // ── Update ─────────────────────────────────────────────────────────────────
        public void UpdateDetails(
            string name,
            string description,
            decimal weight,
            decimal distance,
            decimal length,
            decimal width,
            decimal height,
            decimal baseDeliveryCost,
            string? offerCode,
            string? notes)
        {
            if (Status is PackageStatus.Delivered or PackageStatus.Cancelled)
                throw new PackageDomainException($"Cannot update a package with status '{Status}'.");

            Validate(weight, distance, length, width, height, SenderName, SenderAddress, RecipientName, RecipientAddress);

            Name = name.Trim();
            Description = description.Trim();
            Weight = weight;
            Distance = distance;
            Length = length;
            Width = width;
            Height = height;
            BaseDeliveryCost = baseDeliveryCost;
            OfferCode = offerCode?.Trim().ToUpperInvariant();
            Notes = notes?.Trim();
            MarkUpdated();
            _domainEvents.Add(new PackageUpdatedEvent(Id, TrackingNumber));
        }

        // ── Status transition ──────────────────────────────────────────────────────
        public void UpdateStatus(PackageStatus newStatus, string reason)
        {
            if (!IsValidTransition(Status, newStatus))
                throw new PackageDomainException($"Invalid status transition: {Status} → {newStatus}.");

            Status = newStatus;
            if (newStatus == PackageStatus.Delivered) ActualDelivery = DateTime.UtcNow;
            MarkUpdated();
            _statusHistory.Add(PackageStatusHistory.Create(Id, newStatus, reason));
            _domainEvents.Add(new PackageStatusChangedEvent(Id, TrackingNumber, newStatus));
        }

        // ── Computed ───────────────────────────────────────────────────────────────
        public decimal VolumetricWeight() => (Length * Width * Height) / 5000m;
        public decimal BillableWeight() => Math.Max(Weight, VolumetricWeight());

        // ── Helpers ────────────────────────────────────────────────────────────────
        private static bool IsValidTransition(PackageStatus from, PackageStatus to) =>
            (from, to) switch
            {
                (PackageStatus.Pending, PackageStatus.Processing) => true,
                (PackageStatus.Pending, PackageStatus.Cancelled) => true,
                (PackageStatus.Processing, PackageStatus.InTransit) => true,
                (PackageStatus.Processing, PackageStatus.Cancelled) => true,
                (PackageStatus.InTransit, PackageStatus.OutForDelivery) => true,
                (PackageStatus.InTransit, PackageStatus.Returned) => true,
                (PackageStatus.OutForDelivery, PackageStatus.Delivered) => true,
                (PackageStatus.OutForDelivery, PackageStatus.Returned) => true,
                _ => false
            };

        private static void Validate(
            decimal weight, decimal distance,
            decimal length, decimal width, decimal height,
            string senderName, string senderAddress,
            string recipientName, string recipientAddress)
        {
            if (weight <= 0) throw new PackageDomainException("Weight must be > 0.");
            if (distance <= 0) throw new PackageDomainException("Distance must be > 0.");
            if (length <= 0) throw new PackageDomainException("Length must be > 0.");
            if (width <= 0) throw new PackageDomainException("Width must be > 0.");
            if (height <= 0) throw new PackageDomainException("Height must be > 0.");
            if (string.IsNullOrWhiteSpace(senderName)) throw new PackageDomainException("Sender name required.");
            if (string.IsNullOrWhiteSpace(senderAddress)) throw new PackageDomainException("Sender address required.");
            if (string.IsNullOrWhiteSpace(recipientName)) throw new PackageDomainException("Recipient name required.");
            if (string.IsNullOrWhiteSpace(recipientAddress)) throw new PackageDomainException("Recipient address required.");
        }

        private static string GenerateTrackingNumber()
        {
            var ts = DateTime.UtcNow.ToString("yyMMdd");
            var rnd = Random.Shared.Next(100000, 999999);
            return $"PKG-{ts}-{rnd}";
        }
    }
}
