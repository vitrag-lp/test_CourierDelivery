using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PackageService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Infrastructure.Configurations
{
    public class PackageConfiguration : IEntityTypeConfiguration<Package>
    {
        public void Configure(EntityTypeBuilder<Package> builder)
        {
            builder.ToTable("Packages");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Id).ValueGeneratedNever();

            builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
            builder.Property(p => p.Description).IsRequired().HasMaxLength(1000);
            builder.Property(p => p.TrackingNumber).IsRequired().HasMaxLength(50);
            builder.HasIndex(p => p.TrackingNumber).IsUnique();

            builder.Property(p => p.Weight).HasColumnType("decimal(10,3)");
            builder.Property(p => p.Distance).HasColumnType("decimal(10,3)");
            builder.Property(p => p.Length).HasColumnType("decimal(10,3)");
            builder.Property(p => p.Width).HasColumnType("decimal(10,3)");
            builder.Property(p => p.Height).HasColumnType("decimal(10,3)");

            builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(50);

            builder.Property(p => p.SenderName).IsRequired().HasMaxLength(200);
            builder.Property(p => p.SenderAddress).IsRequired().HasMaxLength(500);
            builder.Property(p => p.RecipientName).IsRequired().HasMaxLength(200);
            builder.Property(p => p.RecipientAddress).IsRequired().HasMaxLength(500);

            builder.Property(p => p.BaseDeliveryCost).HasColumnType("decimal(18,2)");
            builder.Property(p => p.OfferCode).HasMaxLength(50);
            builder.Property(p => p.OfferDiscountPercent).HasColumnType("decimal(5,2)");
            builder.Property(p => p.DeliveryCost).HasColumnType("decimal(18,2)");

            builder.Property(p => p.Notes).HasMaxLength(1000);

            // FinalCost is computed — do not map to column
            builder.Ignore(p => p.FinalCost);
            builder.Ignore(p => p.DomainEvents);

            builder.HasQueryFilter(p => !p.IsDeleted);

            builder.HasMany(p => p.StatusHistory)
                   .WithOne()
                   .HasForeignKey(h => h.PackageId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(p => p.SenderName);
            builder.HasIndex(p => p.RecipientName);
            builder.HasIndex(p => p.Status);
            builder.HasIndex(p => p.CreatedAt);
        }
    }

}
