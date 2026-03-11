using SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace OfferService.Domain.Events
{
    public sealed class OfferCreatedEvent(Guid id, string code, decimal discount) : DomainEvent
    {
        public Guid OfferId { get; } = id;
        public string Code { get; } = code;
        public decimal DiscountPercent { get; } = discount;
    }
}
