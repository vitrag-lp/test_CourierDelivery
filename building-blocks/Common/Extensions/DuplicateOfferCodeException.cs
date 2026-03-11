using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Extensions
{
    public class DuplicateOfferCodeException : Exception
    {
        public DuplicateOfferCodeException(string code)
            : base($"An offer with code '{code}' already exists.") { }
    }

}
