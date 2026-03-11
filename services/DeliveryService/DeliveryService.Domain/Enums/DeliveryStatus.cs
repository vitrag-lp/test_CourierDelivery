
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Domain.Enums
{
    public enum DeliveryStatus
    {
        Calculated = 0,
        PendingVehicle = 1,
        Scheduled = 2,
        Dispatched = 3,
        Delivered = 4,
        Failed = 5
    }
}
