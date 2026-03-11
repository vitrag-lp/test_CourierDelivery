using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using VehicleService.Domain.Interfaces;
using VehicleService.Infrastructure.Data;
using VehicleService.Infrastructure.Service;

namespace VehicleService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration config)
        {
            services.AddDbContext<VehicleDbContext>(opt =>
                opt.UseSqlServer(
                    config.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(VehicleDbContext).Assembly.FullName)
                          .EnableRetryOnFailure(3)
                          .CommandTimeout(30))
                .EnableSensitiveDataLogging()
                );

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }

        public static async Task ApplyMigrationsAsync(IServiceProvider sp)
        {
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<VehicleDbContext>();
            await db.Database.MigrateAsync();
        }
    }
}
