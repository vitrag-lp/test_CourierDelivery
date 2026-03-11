using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OfferService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OfferService.Infrastructure.Configurations
{
    public class OfferSeedConfiguration : IEntityTypeConfiguration<Offer>
    {
        private static readonly DateTime Epoch = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        public void Configure(EntityTypeBuilder<Offer> b)
        {
            b.HasData(
                new
                {
                    Id = new Guid("00000000-0000-0000-0000-000000000001"),
                    Code = "OFR001",
                    Name = "Heavy Long-Haul Discount",
                    Description = "10% discount for heavy packages on long-haul routes (200–500 km, 70–200 kg).",
                    DiscountPercent = 10m,
                    MinWeight = 70m,
                    MaxWeight = 200m,
                    MinDistance = 200m,
                    MaxDistance = 500m,
                    ValidFrom = Epoch,
                    ValidTo = (DateTime?)null,
                    IsActive = true,
                    CreatedAt = Epoch,
                    UpdatedAt = (DateTime?)null,
                    IsDeleted = false
                },
                new
                {
                    Id = new Guid("00000000-0000-0000-0000-000000000002"),
                    Code = "OFR002",
                    Name = "Bulk Short-Haul Discount",
                    Description = "7% discount for bulk packages on short routes (50–150 km, 100–250 kg).",
                    DiscountPercent = 7m,
                    MinWeight = 100m,
                    MaxWeight = 250m,
                    MinDistance = 50m,
                    MaxDistance = 150m,
                    ValidFrom = Epoch,
                    ValidTo = (DateTime?)null,
                    IsActive = true,
                    CreatedAt = Epoch,
                    UpdatedAt = (DateTime?)null,
                    IsDeleted = false
                },
                new
                {
                    Id = new Guid("00000000-0000-0000-0000-000000000003"),
                    Code = "OFR003",
                    Name = "Light Package Discount",
                    Description = "5% discount for light packages on medium routes (50–250 km, 10–150 kg).",
                    DiscountPercent = 5m,
                    MinWeight = 10m,
                    MaxWeight = 150m,
                    MinDistance = 50m,
                    MaxDistance = 250m,
                    ValidFrom = Epoch,
                    ValidTo = (DateTime?)null,
                    IsActive = true,
                    CreatedAt = Epoch,
                    UpdatedAt = (DateTime?)null,
                    IsDeleted = false
                }
            );
        }
    }
}
