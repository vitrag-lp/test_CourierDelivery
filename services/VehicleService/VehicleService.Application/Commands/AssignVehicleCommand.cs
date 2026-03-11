using AutoMapper;
using Common.Extensions;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using VehicleService.Application.DTOs;
using VehicleService.Domain.Interfaces;

namespace VehicleService.Application.Commands
{
    public record AssignVehicleCommand(
       Guid VehicleId,
       Guid PackageId,
       decimal PackageWeight,
       DateTime? ExpectedFreeAt
   ) : IRequest<VehicleDto>;

    public class AssignVehicleCommandValidator : AbstractValidator<AssignVehicleCommand>
    {
        public AssignVehicleCommandValidator()
        {
            RuleFor(x => x.VehicleId).NotEmpty();
            RuleFor(x => x.PackageId).NotEmpty();
            RuleFor(x => x.PackageWeight).GreaterThan(0).LessThanOrEqualTo(50_000);
        }
    }

    public class AssignVehicleCommandHandler(IUnitOfWork uow, IMapper mapper)
        : IRequestHandler<AssignVehicleCommand, VehicleDto>
    {
        public async Task<VehicleDto> Handle(AssignVehicleCommand cmd, CancellationToken ct)
        {
            var vehicle = await uow.Vehicles.GetByIdAsync(cmd.VehicleId, ct)
                ?? throw new VehicleNotFoundException(cmd.VehicleId);

            vehicle.AssignTo(cmd.PackageId, cmd.PackageWeight, cmd.ExpectedFreeAt);
            uow.Vehicles.Update(vehicle);
            await uow.SaveChangesAsync(ct);
            return mapper.Map<VehicleDto>(vehicle);
        }
    }
}
