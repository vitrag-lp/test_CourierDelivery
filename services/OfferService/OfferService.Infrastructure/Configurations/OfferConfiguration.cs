using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OfferService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OfferService.Infrastructure.Configurations
{
    public class OfferConfiguration : IEntityTypeConfiguration<Offer>
    {
        public void Configure(EntityTypeBuilder<Offer> b)
        {
            b.ToTable("Offers");
            b.HasKey(o => o.Id);
            b.Property(o => o.Id).ValueGeneratedNever();

            b.Property(o => o.Code).IsRequired().HasMaxLength(50);
            b.Property(o => o.Name).IsRequired().HasMaxLength(200);
            b.Property(o => o.Description).IsRequired().HasMaxLength(1000);

            b.Property(o => o.DiscountPercent).HasColumnType("decimal(5,2)");
            b.Property(o => o.MinWeight).HasColumnType("decimal(10,3)");
            b.Property(o => o.MaxWeight).HasColumnType("decimal(10,3)");
            b.Property(o => o.MinDistance).HasColumnType("decimal(10,3)");
            b.Property(o => o.MaxDistance).HasColumnType("decimal(10,3)");

            b.HasIndex(o => o.Code).IsUnique();
            b.HasIndex(o => o.IsActive);
            b.HasIndex(o => o.ValidFrom);

            b.HasQueryFilter(o => !o.IsDeleted);

            b.Ignore(o => o.DomainEvents);
        }
    }
}
