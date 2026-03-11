using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Extensions
{
    public class OfferDomainException : Exception
    {
        public OfferDomainException(string message, Exception? inner = null)
        : base(message, inner)
        {

        }
    }

}
