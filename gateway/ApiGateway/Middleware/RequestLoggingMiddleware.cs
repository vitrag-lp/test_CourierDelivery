using System.Diagnostics;

namespace ApiGateway.Middleware
{
    public class RequestLoggingMiddleware(
        RequestDelegate next,
        ILogger<RequestLoggingMiddleware> logger)
    {
        private const string CorrelationHeader = "X-Correlation-Id";

        public async Task InvokeAsync(HttpContext ctx)
        {
            // ── Correlation ID ─────────────────────────────────────────────────────
            var correlationId =
                ctx.Request.Headers[CorrelationHeader].FirstOrDefault()
                ?? Activity.Current?.TraceId.ToString()
                ?? Guid.NewGuid().ToString("N");

            ctx.Request.Headers[CorrelationHeader] = correlationId;
            ctx.Response.Headers[CorrelationHeader] = correlationId;
            ctx.Items["CorrelationId"] = correlationId;

            using var scope = logger.BeginScope(new Dictionary<string, object>
            {
                ["CorrelationId"] = correlationId,
                ["RequestPath"] = ctx.Request.Path.Value ?? string.Empty,
                ["RequestMethod"] = ctx.Request.Method
            });

            var sw = Stopwatch.StartNew();

            try
            {
                await next(ctx);
            }
            finally
            {
                sw.Stop();

                var level = ctx.Response.StatusCode switch
                {
                    >= 500 => LogLevel.Error,
                    >= 400 => LogLevel.Warning,
                    _ => LogLevel.Information
                };

                logger.Log(level,
                    "← {Method} {Path}  {StatusCode}  {ElapsedMs}ms  CorrelationId={CorrelationId}",
                    ctx.Request.Method,
                    ctx.Request.Path,
                    ctx.Response.StatusCode,
                    sw.ElapsedMilliseconds,
                    correlationId);
            }
        }
    }
}
