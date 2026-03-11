using DeliveryService.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Domain.Services
{
    public static class DeliveryCostCalculator
    {
        public const decimal DefaultWeightFactor = 10m;
        public const decimal DefaultDistanceFactor = 5m;
        public const string DefaultCurrency = "INR";

        public static DeliveryCostResult Calculate(
            decimal baseDeliveryCost,
            decimal weight,
            decimal distance,
            decimal weightFactor = DefaultWeightFactor,
            decimal distanceFactor = DefaultDistanceFactor,
            string currency = DefaultCurrency)
        {
            return DeliveryCostResult.Calculate(
                baseDeliveryCost, weight, distance,
                weightFactor, distanceFactor, currency);
        }
    }
}
