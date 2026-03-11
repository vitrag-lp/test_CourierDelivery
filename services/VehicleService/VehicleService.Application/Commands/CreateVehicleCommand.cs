using AutoMapper;
using Common.Extensions;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using VehicleService.Application.DTOs;
using VehicleService.Domain.Entities;
using VehicleService.Domain.Enums;
using VehicleService.Domain.Interfaces;

namespace VehicleService.Application.Commands
{
    public record CreateVehicleCommand(
    string RegistrationNumber,
    string Name,
    VehicleType Type,
    decimal MaxSpeed,
    decimal MaxCarriableWeight,
    string? Notes
) : IRequest<VehicleDto>;

    public class CreateVehicleCommandValidator : AbstractValidator<CreateVehicleCommand>
    {
        public CreateVehicleCommandValidator()
        {
            RuleFor(x => x.RegistrationNumber)
                .NotEmpty().MaximumLength(20)
                .Matches(@"^[A-Z0-9\-]+$")
                .WithMessage("Registration number must be uppercase alphanumeric (A-Z, 0-9, -).");
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Type).IsInEnum();
            RuleFor(x => x.MaxSpeed).GreaterThan(0).LessThanOrEqualTo(300)
                .WithMessage("MaxSpeed must be between 0 and 300 km/h.");
            RuleFor(x => x.MaxCarriableWeight).GreaterThan(0).LessThanOrEqualTo(50_000)
                .WithMessage("MaxCarriableWeight must be between 0 and 50,000 kg.");
            RuleFor(x => x.Notes).MaximumLength(1000).When(x => x.Notes is not null);
        }
    }

    public class CreateVehicleCommandHandler(
        IUnitOfWork uow,
        IMapper mapper,
        ILogger<CreateVehicleCommandHandler> logger)
        : IRequestHandler<CreateVehicleCommand, VehicleDto>
    {
        public async Task<VehicleDto> Handle(CreateVehicleCommand cmd, CancellationToken ct)
        {
            var reg = cmd.RegistrationNumber.Trim().ToUpperInvariant();

            if (await uow.Vehicles.RegistrationExistsAsync(reg, ct))
                throw new DuplicateRegistrationException(reg);

            var vehicle = Vehicle.Create(
                reg, cmd.Name, cmd.Type,
                cmd.MaxSpeed, cmd.MaxCarriableWeight, cmd.Notes);

            await uow.Vehicles.AddAsync(vehicle, ct);
            await uow.SaveChangesAsync(ct);

            return mapper.Map<VehicleDto>(vehicle);
        }
    }
}
