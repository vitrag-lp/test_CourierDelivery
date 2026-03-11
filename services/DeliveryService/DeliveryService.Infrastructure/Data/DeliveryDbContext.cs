using DeliveryService.Domain.Entities;
using DeliveryService.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;

namespace DeliveryService.Infrastructure.Data
{
    public class DeliveryDbContext(DbContextOptions<DeliveryDbContext> options) : DbContext(options)
    {
        public DbSet<DeliveryRecord> DeliveryRecords => Set<DeliveryRecord>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new DeliveryRecordConfiguration());
        }
    }
}
