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
    public record UpdateVehicleCommand(
     Guid Id,
     string Name,
     decimal MaxSpeed,
     decimal MaxCarriableWeight,
     string? Notes
 ) : IRequest<VehicleDto>;

    public class UpdateVehicleCommandValidator : AbstractValidator<UpdateVehicleCommand>
    {
        public UpdateVehicleCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.MaxSpeed).GreaterThan(0).LessThanOrEqualTo(300);
            RuleFor(x => x.MaxCarriableWeight).GreaterThan(0).LessThanOrEqualTo(50_000);
            RuleFor(x => x.Notes).MaximumLength(1000).When(x => x.Notes is not null);
        }
    }

    public class UpdateVehicleCommandHandler(IUnitOfWork uow, IMapper mapper)
        : IRequestHandler<UpdateVehicleCommand, VehicleDto>
    {
        public async Task<VehicleDto> Handle(UpdateVehicleCommand cmd, CancellationToken ct)
        {
            var vehicle = await uow.Vehicles.GetByIdAsync(cmd.Id, ct)
                ?? throw new VehicleNotFoundException(cmd.Id);

            vehicle.UpdateSpecs(cmd.Name, cmd.MaxSpeed, cmd.MaxCarriableWeight, cmd.Notes);
            uow.Vehicles.Update(vehicle);
            await uow.SaveChangesAsync(ct);
            return mapper.Map<VehicleDto>(vehicle);
        }
    }
}
