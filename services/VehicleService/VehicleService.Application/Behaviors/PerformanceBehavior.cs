using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace VehicleService.Application.Behaviors
{
    public sealed class PerformanceBehavior<TRequest, TResponse>(
        ILogger<PerformanceBehavior<TRequest, TResponse>> logger)
        : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {
        private const int WarnMs = 500;
        public async Task<TResponse> Handle(
            TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
        {
            var sw = Stopwatch.StartNew();
            var response = await next();
            if (sw.ElapsedMilliseconds > WarnMs)
                logger.LogWarning("[SLOW] {Request} took {Elapsed}ms",
                    typeof(TRequest).Name, sw.ElapsedMilliseconds);
            return response;
        }
    }
}
