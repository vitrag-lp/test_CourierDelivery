using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OfferService.Domain.Interfaces;
using OfferService.Infrastructure.Data;
using OfferService.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace OfferService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration config)
        {
            services.AddDbContext<OfferDbContext>(opt =>
                opt.UseSqlServer(
                    config.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(OfferDbContext).Assembly.FullName)
                          .EnableRetryOnFailure(3)
                          .CommandTimeout(30)));

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }

        public static async Task ApplyMigrationsAsync(IServiceProvider sp)
        {
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<OfferDbContext>();
            await db.Database.MigrateAsync();
        }
    }
}
