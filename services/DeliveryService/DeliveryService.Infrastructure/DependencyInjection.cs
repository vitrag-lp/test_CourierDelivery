using DeliveryService.Domain.Interfaces;
using DeliveryService.Domain.Services;
using DeliveryService.Infrastructure.Data;
using DeliveryService.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace DeliveryService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration config)
        {
            // ── Database ──────────────────────────────────────────────────────────
            services.AddDbContext<DeliveryDbContext>(opt =>
                opt.UseSqlServer(
                    config.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(DeliveryDbContext).Assembly.FullName)
                          .EnableRetryOnFailure(3)
                          .CommandTimeout(30))
                .EnableSensitiveDataLogging()
                );

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // ── Vehicle Service typed HttpClient with Polly ───────────────────────
            services.AddHttpClient<IVehicleServiceClient, VehicleServiceClient>(client =>
            {
                client.BaseAddress = new Uri(
                    config["ServiceUrls:VehicleService"]
                    ?? throw new InvalidOperationException(
                        "ServiceUrls:VehicleService is not configured."));
                client.Timeout = TimeSpan.FromSeconds(10);
                client.DefaultRequestHeaders.Add("Accept", "application/json");
                client.DefaultRequestHeaders.Add("X-Source-Service", "DeliveryService");
            })
            .AddPolicyHandler((sp, _) => ResiliencePolicies.RetryPolicy(
                sp.GetRequiredService<ILogger<VehicleServiceClient>>()))
            .AddPolicyHandler((sp, _) => ResiliencePolicies.CircuitBreakerPolicy(
                sp.GetRequiredService<ILogger<VehicleServiceClient>>()));

            return services;
        }

        public static async Task ApplyMigrationsAsync(IServiceProvider sp)
        {
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<DeliveryDbContext>();
            await db.Database.MigrateAsync();
        }
    }
}
