using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;
using VehicleService.Domain.Entities;

namespace VehicleService.Infrastructure.Configurations
{
    public class VehicleConfiguration : IEntityTypeConfiguration<Vehicle>
    {
        public void Configure(EntityTypeBuilder<Vehicle> b)
        {
            b.ToTable("Vehicles");
            b.HasKey(v => v.Id);
            b.Property(v => v.Id).ValueGeneratedNever();

            b.Property(v => v.RegistrationNumber).IsRequired().HasMaxLength(20);
            b.Property(v => v.Name).IsRequired().HasMaxLength(200);
            b.Property(v => v.Notes).HasMaxLength(1000).IsRequired(false);

            b.Property(v => v.Type).HasConversion<string>().HasMaxLength(30);
            b.Property(h => h.Status).HasConversion<string>().HasMaxLength(30);

            b.Property(v => v.MaxSpeed).HasColumnType("decimal(8,2)");
            b.Property(v => v.MaxCarriableWeight).HasColumnType("decimal(10,3)");

            b.Property(v => v.CurrentPackageId).IsRequired(false);
            b.Property(v => v.AssignedAt).IsRequired(false);
            b.Property(v => v.ExpectedFreeAt).IsRequired(false);

            b.HasIndex(v => v.RegistrationNumber).IsUnique();
            b.HasIndex(v => v.Status);
            b.HasIndex(v => v.Type);

            b.HasQueryFilter(v => !v.IsDeleted);

            // Navigation to history — owned by the aggregate
            b.HasMany(v => v.History)
             .WithOne()
             .HasForeignKey(h => h.VehicleId)
             .OnDelete(DeleteBehavior.Cascade);

            b.Ignore(v => v.DomainEvents);
            b.Ignore(v => v.IsAvailable);   // computed property
        }
    }
}
