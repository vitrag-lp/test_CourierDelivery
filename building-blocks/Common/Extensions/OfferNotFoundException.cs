using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Extensions
{
    public class OfferNotFoundException : Exception
    {
        public OfferNotFoundException(Guid id) : base($"Offer with ID '{id}' was not found.") { }
        public OfferNotFoundException(string code) : base($"Offer with code '{code}' was not found.") { }
    }
}
