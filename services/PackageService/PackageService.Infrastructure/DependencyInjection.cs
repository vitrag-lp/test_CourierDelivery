using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using PackageService.Domain.Interfaces;
using PackageService.Infrastructure.Data;
using PackageService.Infrastructure.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration config)
        {
            // ── Database ──────────────────────────────────────────────────────────
            services.AddDbContext<PackageDbContext>(opt =>
                opt.UseSqlServer(
                    config.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(PackageDbContext).Assembly.FullName)
                          .EnableRetryOnFailure(3)
                          .CommandTimeout(30)));

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // ── Offer Service HTTP Client ──────────────────────────────────────────
            services.AddHttpClient<IOfferServiceClient, OfferServiceClient>(client =>
            {
                client.BaseAddress = new Uri(
                    config["ServiceUrls:OfferService"]
                    ?? throw new InvalidOperationException("ServiceUrls:OfferService not configured."));
                client.Timeout = TimeSpan.FromSeconds(100);
                client.DefaultRequestHeaders.Add("Accept", "application/json");
                client.DefaultRequestHeaders.Add("X-Source-Service", "PackageService");
            })
            .AddPolicyHandler((sp, _) => ResiliencePolicies.RetryPolicy(
                sp.GetRequiredService<ILogger<OfferServiceClient>>()))
            .AddPolicyHandler((sp, _) => ResiliencePolicies.CircuitBreakerPolicy(
                sp.GetRequiredService<ILogger<OfferServiceClient>>()));

            // ── Delivery Service HTTP Client ───────────────────────────────────────
            services.AddHttpClient<IDeliveryServiceClient, DeliveryServiceClient>(client =>
            {
                client.BaseAddress = new Uri(
                    config["ServiceUrls:DeliveryService"]
                    ?? throw new InvalidOperationException("ServiceUrls:DeliveryService not configured."));
                client.Timeout = TimeSpan.FromSeconds(150);
                client.DefaultRequestHeaders.Add("Accept", "application/json");
                client.DefaultRequestHeaders.Add("X-Source-Service", "PackageService");
            })
            .AddPolicyHandler((sp, _) => ResiliencePolicies.RetryPolicy(
                sp.GetRequiredService<ILogger<DeliveryServiceClient>>()))
            .AddPolicyHandler((sp, _) => ResiliencePolicies.CircuitBreakerPolicy(
                sp.GetRequiredService<ILogger<DeliveryServiceClient>>()));

            return services;
        }

        public static async Task ApplyMigrationsAsync(IServiceProvider sp)
        {
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<PackageDbContext>();
            await db.Database.MigrateAsync();
        }
    }
}
