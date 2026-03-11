using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace DeliveryService.Application.Behaviors
{
    public sealed class LoggingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull
    {
        private readonly ILogger<LoggingBehavior<TRequest, TResponse>> logger;
        public LoggingBehavior(ILogger<LoggingBehavior<TRequest, TResponse>> _logger)
        {
            logger = _logger;
        }
        public async Task<TResponse> Handle(
        TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
        {
            var name = typeof(TRequest).Name;
            var sw = Stopwatch.StartNew();
            logger.LogInformation("[START] {Request}", name);
            try
            {
                var response = await next();
                logger.LogInformation("[END]   {Request} ({Elapsed}ms)", name, sw.ElapsedMilliseconds);
                return response;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "[ERROR] {Request} ({Elapsed}ms)", name, sw.ElapsedMilliseconds);
                throw;
            }
        }

    }
}
