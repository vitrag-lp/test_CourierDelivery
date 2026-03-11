using Microsoft.EntityFrameworkCore;
using OfferService.Domain.Entities;
using OfferService.Infrastructure.Configurations;

namespace OfferService.Infrastructure.Data
{

    public class OfferDbContext : DbContext
    {
        public OfferDbContext(DbContextOptions<OfferDbContext> options) : base(options)
        {

        }

        public DbSet<Offer> Offers => Set<Offer>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new OfferConfiguration());
            modelBuilder.ApplyConfiguration(new OfferSeedConfiguration());
        }
    }
}
