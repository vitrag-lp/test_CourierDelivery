using Common.Extensions;
using DeliveryService.Application.DTOs;
using DeliveryService.Domain.Interfaces;
using DeliveryService.Domain.Services;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Application.Commands
{
    public record ScheduleDeliveryCommand(
     Guid PackageId,
     decimal Weight,
     decimal Distance
 ) : IRequest<DeliveryScheduleResponseDto>;

    // ─── Validator ────────────────────────────────────────────────────────────────
    public class ScheduleDeliveryCommandValidator : AbstractValidator<ScheduleDeliveryCommand>
    {
        public ScheduleDeliveryCommandValidator()
        {
            RuleFor(x => x.PackageId).NotEmpty();
            RuleFor(x => x.Weight).GreaterThan(0).LessThanOrEqualTo(1000);
            RuleFor(x => x.Distance).GreaterThan(0).LessThanOrEqualTo(20_000);
        }
    }

    // ─── Handler ─────────────────────────────────────────────────────────────────
    public class ScheduleDeliveryCommandHandler(
        IUnitOfWork uow,
        IVehicleServiceClient vehicleClient,
        ILogger<ScheduleDeliveryCommandHandler> logger)
        : IRequestHandler<ScheduleDeliveryCommand, DeliveryScheduleResponseDto>
    {
        public async Task<DeliveryScheduleResponseDto> Handle(
            ScheduleDeliveryCommand cmd, CancellationToken ct)
        {
            var record = await uow.Deliveries.GetByPackageIdAsync(cmd.PackageId, ct)
                ?? throw new DeliveryRecordNotFoundException(cmd.PackageId);

            var vehicles = await vehicleClient.GetAvailableVehiclesAsync(ct);
            var schedule = DeliveryScheduler.Schedule(cmd.Weight, cmd.Distance, vehicles);
             
            record.ApplySchedule(schedule);
            uow.Deliveries.Update(record);
            await uow.SaveChangesAsync();

            return new DeliveryScheduleResponseDto(
                record.Id,
                cmd.PackageId,
                schedule.IsScheduled,
                schedule.AssignedVehicleId,
                schedule.AssignedVehicleName,
                schedule.VehicleMaxSpeed,
                schedule.EstimatedHours,
                schedule.EstimatedDelivery,
                schedule.Message);
        }
    }

}
