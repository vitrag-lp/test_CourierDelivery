using DeliveryService.Application.DTOs;
using DeliveryService.Application.Settings;
using DeliveryService.Domain.Entities;
using DeliveryService.Domain.Interfaces;
using DeliveryService.Domain.Services;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Application.Commands
{
    public record CalculateDeliveryCostCommand(
      Guid PackageId,
      decimal Weight,
      decimal Distance,
      decimal BaseDeliveryCost
  ) : IRequest<DeliveryCostResponseDto>;

    // ─── Validator ────────────────────────────────────────────────────────────────
    public class CalculateDeliveryCostCommandValidator
        : AbstractValidator<CalculateDeliveryCostCommand>
    {
        public CalculateDeliveryCostCommandValidator()
        {
            RuleFor(x => x.PackageId).NotEmpty();
            RuleFor(x => x.Weight).GreaterThan(0).LessThanOrEqualTo(1000);
            RuleFor(x => x.Distance).GreaterThan(0).LessThanOrEqualTo(20_000);
            RuleFor(x => x.BaseDeliveryCost).GreaterThanOrEqualTo(0);
        }
    }

    // ─── Handler ─────────────────────────────────────────────────────────────────
    public class CalculateDeliveryCostCommandHandler(
        IUnitOfWork uow,
        IOptions<DeliverySettings> settings,
        ILogger<CalculateDeliveryCostCommandHandler> logger)
        : IRequestHandler<CalculateDeliveryCostCommand, DeliveryCostResponseDto>
    {
        public async Task<DeliveryCostResponseDto> Handle(
            CalculateDeliveryCostCommand cmd, CancellationToken ct)
        {
            var cfg = settings.Value;

            var cost = DeliveryCostCalculator.Calculate(
                cmd.BaseDeliveryCost,
                cmd.Weight,
                cmd.Distance,
                cfg.WeightFactor,
                cfg.DistanceFactor,
                cfg.Currency);

            var record = DeliveryRecord.CreateFromCost(cmd.PackageId, cost);
            await uow.Deliveries.AddAsync(record);
            await uow.SaveChangesAsync();

            return new DeliveryCostResponseDto(
                record.Id,
                cmd.PackageId,
                cost.BaseDeliveryCost,
                cost.Weight,
                cost.Distance,
                cost.WeightCharge,
                cost.DistanceCharge,
                cost.TotalCost,
                cost.Currency,
                $"Delivery cost calculated successfully. Total: {cost.TotalCost} {cost.Currency}");
        }
    }
}
