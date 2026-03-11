using System.Text;
using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Swashbuckle.AspNetCore.SwaggerGen;

using ApiGateway.Configuration;
using Microsoft.OpenApi;

namespace ApiGateway.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddGatewaySwagger(
            this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();

            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Courier Platform — API Gateway",
                    Version = "v1",
                    Contact = new OpenApiContact
                    {
                        Name = "Courier Platform Team",
                        Email = "platform@courier.internal"
                    }
                });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Paste your JWT:  **Bearer {token}**"
                });
            });

            return services;
        }

        public static IServiceCollection AddGatewayHealthChecks(
            this IServiceCollection services,
            IConfiguration config)
        {
            var urls = config
                .GetSection(ServiceUrlsSettings.SectionName)
                .Get<ServiceUrlsSettings>()
                ?? throw new InvalidOperationException("ServiceUrls section is missing.");

            services.AddHealthChecks()
                .AddUrlGroup(new Uri($"{urls.PackageService}/health"),
                    name: "package-service", tags: ["downstream"])
                .AddUrlGroup(new Uri($"{urls.OfferService}/health"),
                    name: "offer-service", tags: ["downstream"])
                .AddUrlGroup(new Uri($"{urls.DeliveryService}/health"),
                    name: "delivery-service", tags: ["downstream"])
                .AddUrlGroup(new Uri($"{urls.VehicleService}/health"),
                    name: "vehicle-service", tags: ["downstream"]);

            return services;
        }
    }
}
