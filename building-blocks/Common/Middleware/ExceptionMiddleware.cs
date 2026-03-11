using Common.Exceptions;
using Common.Extensions;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using SharedKernel;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace Common.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate next;
        private readonly ILogger<ExceptionHandlingMiddleware> logger;

        private static readonly JsonSerializerOptions JsonOpts =
            new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

        public ExceptionHandlingMiddleware(RequestDelegate _next, ILogger<ExceptionHandlingMiddleware> _logger)
        {
            next = _next;
            logger = _logger;
        }

        public async Task InvokeAsync(HttpContext ctx)
        {
            try
            {
                await next(ctx);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unhandled exception for {Method} {Path}", ctx.Request.Method, ctx.Request.Path);
                await HandleAsync(ctx, ex);
            }
        }

        private static async Task HandleAsync(HttpContext ctx, Exception ex)
        {
            ctx.Response.ContentType = "application/json";

            var (status, title, message, details) = ex switch
            {
                PackageNotFoundException e => (404, "Not Found", e.Message, null as IEnumerable<string>),
                PackageDomainException e => (400, "Business Rule Violation", e.Message, null),
                ExternalServiceException e => (502, "External Service Error", e.Message, null),
                ValidationException e => (400, "Validation Failed", "One or more validation errors occurred.",
                                                        e.Errors.Select(err => err.ErrorMessage)),
                OperationCanceledException _ => (503, "Request Cancelled", "The request was cancelled.", null),

                DeliveryRecordNotFoundException e => (404, "Not Found", e.Message, null as IEnumerable<string>),
                DeliveryDomainException e => (400, "Business Rule Violation", e.Message, null),
                VehicleServiceException e => (502, "Vehicle Service Error", e.Message, null),

                OfferNotFoundException e => (404, "Not Found", e.Message, null as IEnumerable<string>),
                DuplicateOfferCodeException e => (409, "Conflict", e.Message, null),
                OfferDomainException e => (400, "Business Rule Violation", e.Message, null),


                VehicleNotFoundException e => (404, "Not Found", e.Message, null as IEnumerable<string>),
                DuplicateRegistrationException e => (409, "Conflict", e.Message, null),
                VehicleDomainException e => (400, "Business Rule Violation", e.Message, null),


                _ => (500, "Internal Server Error", "An unexpected error occurred.", null)
            };

            ctx.Response.StatusCode = status;

            var body = new ErrorResponse(status, title, message, details);
            await ctx.Response.WriteAsync(JsonSerializer.Serialize(body, JsonOpts));
        }
    }

}
