using DeliveryService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeliveryService.Infrastructure.Configurations
{
    public class DeliveryRecordConfiguration : IEntityTypeConfiguration<DeliveryRecord>
    {
        public void Configure(EntityTypeBuilder<DeliveryRecord> b)
        {
            b.ToTable("DeliveryRecords");
            b.HasKey(r => r.Id);
            b.Property(r => r.Id).ValueGeneratedNever();

            // Package reference
            b.Property(r => r.PackageId).IsRequired();
            b.HasIndex(r => r.PackageId);

            // Physical attributes
            b.Property(r => r.Weight).HasColumnType("decimal(10,3)").IsRequired();
            b.Property(r => r.Distance).HasColumnType("decimal(10,3)").IsRequired();

            // Cost columns
            b.Property(r => r.BaseDeliveryCost).HasColumnType("decimal(18,2)").IsRequired();
            b.Property(r => r.WeightCharge).HasColumnType("decimal(18,2)").IsRequired();
            b.Property(r => r.DistanceCharge).HasColumnType("decimal(18,2)").IsRequired();
            b.Property(r => r.TotalCost).HasColumnType("decimal(18,2)").IsRequired();
            b.Property(r => r.Currency).HasMaxLength(10).IsRequired();

            // Scheduling columns
            b.Property(r => r.AssignedVehicleId).IsRequired(false);
            b.Property(r => r.AssignedVehicleName).HasMaxLength(200).IsRequired(false);
            b.Property(r => r.VehicleMaxSpeed).HasColumnType("decimal(10,2)").IsRequired(false);
            b.Property(r => r.EstimatedHours).IsRequired(false);
            b.Property(r => r.EstimatedDelivery).IsRequired(false);
            b.Property(r => r.IsScheduled).HasDefaultValue(false);
            b.Property(r => r.ScheduleMessage).HasMaxLength(1000).IsRequired(false);

            // Status
            b.Property(r => r.Status).HasConversion<string>().HasMaxLength(50);
            b.HasIndex(r => r.Status);

            // Audit
            b.Property(r => r.CreatedAt).IsRequired();
            b.Property(r => r.UpdatedAt).IsRequired(false);
            b.Property(r => r.IsDeleted).HasDefaultValue(false);

            b.HasQueryFilter(r => !r.IsDeleted);
            b.HasIndex(r => r.CreatedAt);

            b.Ignore(r => r.DomainEvents);
        }
    }
}
