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
    public record ReleaseVehicleCommand(Guid VehicleId, string Reason) : IRequest<VehicleDto>;

    public class ReleaseVehicleCommandValidator : AbstractValidator<ReleaseVehicleCommand>
    {
        public ReleaseVehicleCommandValidator()
        {
            RuleFor(x => x.VehicleId).NotEmpty();
            RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
        }
    }

    public class ReleaseVehicleCommandHandler(IUnitOfWork uow, IMapper mapper)
        : IRequestHandler<ReleaseVehicleCommand, VehicleDto>
    {
        public async Task<VehicleDto> Handle(ReleaseVehicleCommand cmd, CancellationToken ct)
        {
            var vehicle = await uow.Vehicles.GetByIdAsync(cmd.VehicleId, ct)
                ?? throw new VehicleNotFoundException(cmd.VehicleId);

            vehicle.Release(cmd.Reason);
            uow.Vehicles.Update(vehicle);
            await uow.SaveChangesAsync(ct);
            return mapper.Map<VehicleDto>(vehicle);
        }
    }
}
