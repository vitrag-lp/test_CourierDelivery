using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using VehicleService.Domain.Entities;

namespace VehicleService.Infrastructure.Configurations
{
    public class VehicleAvailabilityHistoryConfiguration
     : IEntityTypeConfiguration<VehicleAvailabilityHistory>
    {
        public void Configure(EntityTypeBuilder<VehicleAvailabilityHistory> b)
        {
            b.ToTable("VehicleAvailabilityHistories");
            b.HasKey(h => h.Id);
            b.Property(h => h.Id).ValueGeneratedNever();
            b.Property(h => h.VehicleId).IsRequired();
            b.Property(h => h.Status).HasConversion<string>().HasMaxLength(30);
            b.Property(h => h.Reason).HasMaxLength(1000).IsRequired();
            b.Property(h => h.ChangedAt).IsRequired();

            b.HasIndex(h => h.VehicleId);
            b.HasIndex(h => h.ChangedAt);
        }
    }
}
