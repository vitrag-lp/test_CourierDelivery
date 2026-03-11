using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Common.Extensions
{
    public class DeliveryDomainException : Exception
    {
        public DeliveryDomainException(string message, Exception? inner = null) : base(message, inner)
        {

        }
    }


}
