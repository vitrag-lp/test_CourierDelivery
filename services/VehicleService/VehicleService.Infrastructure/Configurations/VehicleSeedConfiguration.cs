using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using VehicleService.Domain.Entities;
using VehicleService.Domain.Enums;

namespace VehicleService.Infrastructure.Configurations
{
    public class VehicleSeedConfiguration : IEntityTypeConfiguration<Vehicle>
    {
        private static readonly DateTime Epoch = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public void Configure(EntityTypeBuilder<Vehicle> b)
        {
            b.HasData(
                Seed("00000000-0000-0000-0000-000000000001",
                    "MH12AB1234", "Swift Bike 1", VehicleType.Bike,
                    maxSpeed: 30, maxWeight: 100,
                    "Urban courier bike — ideal for packages under 100 kg."),

                Seed("00000000-0000-0000-0000-000000000002",
                    "MH12AB5678", "Rapid MotorBike 1", VehicleType.MotorBike,
                    maxSpeed: 60, maxWeight: 50,
                    "High-speed motor bike for lightweight urgent parcels."),

                Seed("00000000-0000-0000-0000-000000000003",
                    "MH12CD1111", "City Van 1", VehicleType.Van,
                    maxSpeed: 70, maxWeight: 200,
                    "Medium-capacity van for city and suburban deliveries."),

                Seed("00000000-0000-0000-0000-000000000004",
                    "MH12CD2222", "City Van 2", VehicleType.Van,
                    maxSpeed: 70, maxWeight: 200,
                    "Second medium-capacity van — twin to Van 1."),

                Seed("00000000-0000-0000-0000-000000000005",
                    "MH12EF3333", "Heavy Truck 1", VehicleType.Truck,
                    maxSpeed: 50, maxWeight: 1500,
                    "Large truck for bulk and heavy freight."),

                Seed("00000000-0000-0000-0000-000000000006",
                    "MH12GH4444", "Eco Electric 1", VehicleType.ElectricCar,
                    maxSpeed: 80, maxWeight: 150,
                    "Zero-emission electric car for mid-weight deliveries.")
            );
        }

        private static object Seed(
            string guid, string reg, string name, VehicleType type,
            decimal maxSpeed, decimal maxWeight, string notes) =>
            new
            {
                Id = new Guid(guid),
                RegistrationNumber = reg,
                Name = name,
                Type = type,
                MaxSpeed = maxSpeed,
                MaxCarriableWeight = maxWeight,
                Status = VehicleStatus.Available,
                Notes = notes,
                IsDeleted = false,
                CreatedAt = Epoch,
                UpdatedAt = (DateTime?)null,
                CurrentPackageId = (Guid?)null,
                AssignedAt = (DateTime?)null,
                ExpectedFreeAt = (DateTime?)null
            };
    }

}
