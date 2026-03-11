using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Application.Request
{
    public class CalculateRequest
    {
        public CalculateRequest(Guid packageId, decimal weight, decimal distance, decimal baseDeliveryCost)
        {
            PackageId = packageId;
            Weight = weight;
            Distance = distance;
            BaseDeliveryCost = baseDeliveryCost;
        }

        public Guid PackageId { get; set; }
        public decimal Weight { get; set; }          
        public decimal Distance { get; set; }        
        public decimal BaseDeliveryCost { get; set; }
    }

    public class ScheduleRequest
    {
        public ScheduleRequest(Guid packageId, decimal weight, decimal distance)
        {
            PackageId = packageId;
            Weight = weight;
            Distance = distance;
        }

        public Guid PackageId { get; set; }
        public decimal Weight { get; set; }          
        public decimal Distance { get; set; }  
    }
    public class FailDeliveryRequest
    {
        public FailDeliveryRequest(string reason)
        {
            Reason = reason;
        }
        public string Reason { get; set; }          
    }

}
