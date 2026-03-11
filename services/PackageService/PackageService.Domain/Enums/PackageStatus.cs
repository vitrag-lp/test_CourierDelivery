using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Domain.Enums
{
    public enum PackageStatus
    {
        Pending = 0,
        Processing = 1,
        InTransit = 2,
        OutForDelivery = 3,
        Delivered = 4,
        Returned = 5,
        Cancelled = 6
    }
}
