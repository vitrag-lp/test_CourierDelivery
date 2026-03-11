using System;
using System.Collections.Generic;
using System.Text;

namespace Common.Extensions
{
    public class DeliveryRecordNotFoundException : Exception
    {
        public DeliveryRecordNotFoundException(Guid id)
            : base($"Delivery record '{id}' was not found.") { }
    }
}
