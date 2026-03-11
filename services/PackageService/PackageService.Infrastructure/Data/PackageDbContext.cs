using Microsoft.EntityFrameworkCore;
using PackageService.Domain.Entities;
using PackageService.Infrastructure.Configurations;

namespace PackageService.Infrastructure.Data
{
    public class PackageDbContext : DbContext
    {
        public PackageDbContext(DbContextOptions<PackageDbContext> options) : base(options) { }

        public DbSet<Package> Packages => Set<Package>();
        public DbSet<PackageStatusHistory> PackageStatusHistories => Set<PackageStatusHistory>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new PackageConfiguration());
            modelBuilder.ApplyConfiguration(new PackageStatusHistoryConfiguration());
        }
    }
}
