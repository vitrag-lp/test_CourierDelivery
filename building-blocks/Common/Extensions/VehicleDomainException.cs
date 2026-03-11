using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Extensions
{
    public class VehicleDomainException : Exception
    {
        public VehicleDomainException(string message, Exception? inner = null)
         : base(message, inner) { }
    }

}
