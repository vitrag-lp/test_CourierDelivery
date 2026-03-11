using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Application.Settings
{
    public sealed class DeliverySettings
    {
        public const string SectionName = "DeliverySettings";

        public decimal WeightFactor { get; init; } = 10m;

        public decimal DistanceFactor { get; init; } = 5m;

        public string Currency { get; init; } = "INR";
    }

}
