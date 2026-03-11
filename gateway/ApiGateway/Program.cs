using ApiGateway.Configuration;
using ApiGateway.Extensions;
using ApiGateway.Middleware;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Serilog;
using Serilog.Events;
using System.Text.Json;

using MMLib.SwaggerForOcelot.DependencyInjection;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Ocelot.Provider.Polly;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((ctx, services, cfg) => cfg
        .ReadFrom.Configuration(ctx.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .Enrich.WithMachineName()
        .Enrich.WithThreadId()
        .Enrich.WithProperty("Application", "Courier.ApiGateway")
        .WriteTo.Console(outputTemplate:
            "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}  <{SourceContext}>{NewLine}{Exception}")
        .WriteTo.File(
            "logs/gateway-.log",
            rollingInterval: RollingInterval.Day,
            outputTemplate:
                "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] " +
                "[{CorrelationId}] {Message:lj}{NewLine}{Exception}"));

    builder.Configuration
        .SetBasePath(builder.Environment.ContentRootPath)
        .AddJsonFile("ocelot.json", optional: false, reloadOnChange: true)
        .AddJsonFile($"ocelot.{builder.Environment.EnvironmentName}.json",
                     optional: true, reloadOnChange: true)
        .AddEnvironmentVariables();

    builder.Services
        .AddOcelot(builder.Configuration)
        .AddPolly();

    builder.Services.AddSwaggerForOcelot(builder.Configuration);

    builder.Services.AddGatewaySwagger();

    builder.Services.AddGatewayHealthChecks(builder.Configuration);

    // ── CORS ───────────────────────────────────────────────────────────────────
    builder.Services.AddCors(opt =>
        opt.AddPolicy("GatewayPolicy", p => p
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader()
            .WithExposedHeaders("X-Correlation-Id", "X-Api-Version"
            //, "X-Rate-Limit-Limit",
            //                    "X-Rate-Limit-Remaining", "X-Rate-Limit-Reset"
                                )));

    builder.Services.AddMemoryCache();


    var app = builder.Build();

    app.UseMiddleware<GlobalExceptionMiddleware>();

    app.UseMiddleware<RequestLoggingMiddleware>();

    app.UseSerilogRequestLogging(opts =>
    {
        opts.MessageTemplate =
            "HTTP {RequestMethod} {RequestPath} → {StatusCode}  {Elapsed:0.0}ms";
        opts.GetLevel = (httpCtx, elapsed, ex) =>
            ex is not null || httpCtx.Response.StatusCode >= 500 ? LogEventLevel.Error
            : elapsed > 2000 ? LogEventLevel.Warning
            : LogEventLevel.Information;
        opts.EnrichDiagnosticContext = (diag, httpCtx) =>
        {
            diag.Set("CorrelationId", httpCtx.Items["CorrelationId"] ?? "n/a");
            diag.Set("ClientIp", httpCtx.Connection.RemoteIpAddress?.ToString() ?? "n/a");
        };
    });

    app.UseHttpsRedirection();
    app.UseCors("GatewayPolicy");

    //app.UseAuthentication();
    //app.UseAuthorization();

    if (app.Environment.IsDevelopment() || app.Environment.IsStaging())
    {
        app.UseSwagger();
        app.UseSwaggerForOcelotUI(opts =>
        {
            opts.PathToSwaggerGenerator = "/swagger/docs";
            opts.ReConfigureUpstreamSwaggerJson = AlterUpstreamSwaggerJson;
        });
    }

    app.MapGet("/", () => Results.Redirect("/swagger"))
        .ExcludeFromDescription();

    app.MapGet("/gateway/info", (IConfiguration cfg, IHostEnvironment env) =>
        Results.Ok(new
        {
            Name = "Courier.ApiGateway",
            Version = "1.0.0",
            GatewayType = "Ocelot",
            Environment = env.EnvironmentName,
            Timestamp = DateTime.UtcNow,
            Services = new
            {
                PackageService = cfg["ServiceUrls:PackageService"],
                OfferService = cfg["ServiceUrls:OfferService"],
                DeliveryService = cfg["ServiceUrls:DeliveryService"],
                VehicleService = cfg["ServiceUrls:VehicleService"]
            },
            Routes = new[]
            {
                new { Upstream = "/api/packages/**",   Downstream = "https://localhost:44398/api/packages/**"  },
                new { Upstream = "/api/offers/**",     Downstream = "https://localhost:44383/api/offers/**"    },
                new { Upstream = "/api/Delivery/**", Downstream = "https://localhost:44338/api/Delivery/**"  },
                new { Upstream = "/api/vehicles/**",   Downstream = "https://localhost:44356/api/vehicles/**"  }
            }
        }))
        .WithName("GatewayInfo")
        .WithSummary("Gateway metadata and routing table")
        .WithTags("Gateway")
        //.RequireAuthorization("authenticated")
        ;

    app.MapHealthChecks("/health", new HealthCheckOptions
    {
        ResponseWriter = WriteHealthJson,
        AllowCachingResponses = false
    });

    app.MapHealthChecks("/health/downstream", new HealthCheckOptions
    {
        Predicate = h => h.Tags.Contains("downstream"),
        ResponseWriter = WriteHealthJson,
        AllowCachingResponses = false
    });

    await app.UseOcelot();

    await app.RunAsync();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "💥 Courier.ApiGateway terminated unexpectedly");
    throw;
}
finally
{
    Log.CloseAndFlush();
}



static Task WriteHealthJson(HttpContext ctx, HealthReport report)
{
    ctx.Response.ContentType = "application/json";
    var result = JsonSerializer.Serialize(new
    {
        status = report.Status.ToString(),
        duration = Math.Round(report.TotalDuration.TotalMilliseconds, 1),
        timestamp = DateTime.UtcNow,
        checks = report.Entries.Select(e => new
        {
            name = e.Key,
            status = e.Value.Status.ToString(),
            description = e.Value.Description,
            duration = Math.Round(e.Value.Duration.TotalMilliseconds, 1),
            tags = e.Value.Tags
        })
    }, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });
    return ctx.Response.WriteAsync(result);
}
static string AlterUpstreamSwaggerJson(HttpContext context, string swaggerJson)
    => swaggerJson;