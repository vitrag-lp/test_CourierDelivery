using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PackageService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Infrastructure.Configurations
{
    public class PackageStatusHistoryConfiguration : IEntityTypeConfiguration<PackageStatusHistory>
    {
        public void Configure(EntityTypeBuilder<PackageStatusHistory> builder)
        {
            builder.ToTable("PackageStatusHistories");
            builder.HasKey(h => h.Id);
            builder.Property(h => h.Id).ValueGeneratedNever();
            builder.Property(h => h.Status).HasConversion<string>().HasMaxLength(50);
            builder.Property(h => h.Reason).IsRequired().HasMaxLength(500);
            builder.HasIndex(h => h.PackageId);
            builder.HasIndex(h => h.ChangedAt);
        }
    }
}
