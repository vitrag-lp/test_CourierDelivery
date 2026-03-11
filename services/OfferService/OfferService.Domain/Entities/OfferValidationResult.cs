using System;
using System.Collections.Generic;
using System.Text;

namespace OfferService.Domain.Entities
{
    public sealed class OfferValidationResult
    {
        public bool IsValid { get; }
        public string OfferCode { get; }
        public decimal DiscountPercent { get; }   // 0 when invalid
        public string? Message { get; }

        private OfferValidationResult(bool valid, string code, decimal discount, string? message)
        {
            IsValid = valid;
            OfferCode = code;
            DiscountPercent = discount;
            Message = message;
        }

        public static OfferValidationResult Valid(string code, decimal discount) =>
            new(true, code, discount, $"Offer '{code}' applied — {discount}% discount.");

        public static OfferValidationResult Invalid(string code, string reason) =>
            new(false, code, 0m, reason);
    }
}
