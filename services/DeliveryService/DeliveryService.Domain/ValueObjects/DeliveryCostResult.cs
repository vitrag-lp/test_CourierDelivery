using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Domain.ValueObjects
{
    public sealed class DeliveryCostResult
    {
        public decimal BaseDeliveryCost { get; }
        public decimal Weight { get; }
        public decimal Distance { get; }
        public decimal WeightCharge { get; }   // Weight  × WeightFactor
        public decimal DistanceCharge { get; }   // Distance × DistanceFactor
        public decimal TotalCost { get; }   // BaseDeliveryCost + WeightCharge + DistanceCharge
        public string Currency { get; }

        private DeliveryCostResult(
            decimal baseDeliveryCost, decimal weight, decimal distance,
            decimal weightFactor, decimal distanceFactor, string currency)
        {
            BaseDeliveryCost = baseDeliveryCost;
            Weight = weight;
            Distance = distance;
            WeightCharge = Math.Round(weight * weightFactor, 2);
            DistanceCharge = Math.Round(distance * distanceFactor, 2);
            TotalCost = Math.Round(baseDeliveryCost + WeightCharge + DistanceCharge, 2);
            Currency = currency;
        }

        public static DeliveryCostResult Calculate(
            decimal baseDeliveryCost,
            decimal weight,
            decimal distance,
            decimal weightFactor = 10m,    // default: ₹10 per kg
            decimal distanceFactor = 5m,     // default: ₹5  per km
            string currency = "INR")
        {
            if (weight <= 0) throw new ArgumentException("Weight must be > 0.", nameof(weight));
            if (distance <= 0) throw new ArgumentException("Distance must be > 0.", nameof(distance));

            return new DeliveryCostResult(
                baseDeliveryCost, weight, distance,
                weightFactor, distanceFactor, currency);
        }
    }
}
