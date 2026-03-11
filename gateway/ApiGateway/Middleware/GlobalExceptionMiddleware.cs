using System.Text.Json;

namespace ApiGateway.Middleware
{
    public class GlobalExceptionMiddleware(
       RequestDelegate next,
       ILogger<GlobalExceptionMiddleware> logger,
       IHostEnvironment env)
    {
        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = false
        };

        public async Task InvokeAsync(HttpContext ctx)
        {
            try
            {
                await next(ctx);
            }
            catch (Exception ex)
            {
                await HandleAsync(ctx, ex);
            }
        }

        private async Task HandleAsync(HttpContext ctx, Exception ex)
        {
            var correlationId = ctx.Items.TryGetValue("CorrelationId", out var cid)
                ? cid?.ToString() : "n/a";

            logger.LogError(ex,
                "Unhandled gateway exception  CorrelationId={CorrelationId}  {Method} {Path}",
                correlationId, ctx.Request.Method, ctx.Request.Path);

            var (status, title) = ex switch
            {
                BadHttpRequestException => (400, "Bad Request"),
                UnauthorizedAccessException => (401, "Unauthorized"),
                KeyNotFoundException => (404, "Not Found"),
                InvalidOperationException => (400, "Invalid Operation"),
                OperationCanceledException => (503, "Request Cancelled"),
                HttpRequestException => (502, "Bad Gateway — upstream error"),
                _ => (500, "Internal Gateway Error")
            };

            if (ctx.Response.HasStarted)
            {
                logger.LogWarning(
                    "Cannot write error response — response already started  CorrelationId={CorrelationId}",
                    correlationId);
                return;
            }

            ctx.Response.Clear();
            ctx.Response.StatusCode = status;
            ctx.Response.ContentType = "application/json";

            var body = new GatewayErrorResponse(
                StatusCode: status,
                Title: title,
                Message: env.IsDevelopment() ? ex.Message : "An unexpected gateway error occurred.",
                CorrelationId: correlationId,
                Detail: env.IsDevelopment() ? ex.StackTrace : null
            );

            await ctx.Response.WriteAsync(JsonSerializer.Serialize(body, JsonOpts));
        }
    }

    /// <summary>Standard error envelope returned by the gateway on unhandled exceptions.</summary>
    public sealed record GatewayErrorResponse(
        int StatusCode,
        string Title,
        string Message,
        string? CorrelationId = null,
        string? Detail = null
    );
}
