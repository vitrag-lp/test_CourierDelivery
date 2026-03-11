using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace DeliveryService.Application.Behaviors
{
    public sealed class PerformanceBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {
        private readonly ILogger<PerformanceBehavior<TRequest, TResponse>> logger;
        private const int WarnThresholdMs = 500;
        public PerformanceBehavior(ILogger<PerformanceBehavior<TRequest, TResponse>> _logger)
        {
            this.logger = _logger;
        }

        public async Task<TResponse> Handle(
            TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
        {
            var sw = Stopwatch.StartNew();
            var response = await next();
            if (sw.ElapsedMilliseconds > WarnThresholdMs)
                logger.LogWarning("[SLOW] {Request} took {Elapsed}ms",
                    typeof(TRequest).Name, sw.ElapsedMilliseconds);
            return response;
        }
    }
}
