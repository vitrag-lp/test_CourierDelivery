using Microsoft.EntityFrameworkCore;
using VehicleService.Domain.Entities;
using VehicleService.Infrastructure.Configurations;

namespace VehicleService.Infrastructure.Data
{
    public class VehicleDbContext(DbContextOptions<VehicleDbContext> options) : DbContext(options)
    {
        public DbSet<Vehicle> Vehicles => Set<Vehicle>();
        public DbSet<VehicleAvailabilityHistory> Histories => Set<VehicleAvailabilityHistory>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new VehicleConfiguration());
            modelBuilder.ApplyConfiguration(new VehicleAvailabilityHistoryConfiguration());
            modelBuilder.ApplyConfiguration(new VehicleSeedConfiguration());

            //modelBuilder.Entity<Vehicle>().HasData(
            //    new Vehicle
            //    {
            //        Status = VehicleService.Domain.Enums.VehicleStatus.Available,
            //    });
        }
    }
}
