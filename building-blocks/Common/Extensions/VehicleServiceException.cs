using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Extensions
{
    public class VehicleServiceException : Exception
    {
        public VehicleServiceException(string message, Exception? inner = null)
         : base(message, inner) { }
    }

}
