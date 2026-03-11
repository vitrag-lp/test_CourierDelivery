using AutoMapper;
using Common.Extensions;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using VehicleService.Application.DTOs;
using VehicleService.Domain.Interfaces;

namespace VehicleService.Application.Queries
{
    public record GetVehicleByRegistrationQuery(string RegistrationNumber) : IRequest<VehicleDto>;

    public class GetVehicleByRegistrationQueryValidator
        : AbstractValidator<GetVehicleByRegistrationQuery>
    {
        public GetVehicleByRegistrationQueryValidator()
            => RuleFor(x => x.RegistrationNumber).NotEmpty().MaximumLength(20);
    }

    public class GetVehicleByRegistrationQueryHandler(IUnitOfWork uow, IMapper mapper)
        : IRequestHandler<GetVehicleByRegistrationQuery, VehicleDto>
    {
        public async Task<VehicleDto> Handle(GetVehicleByRegistrationQuery q, CancellationToken ct)
        {
            var reg = q.RegistrationNumber.Trim().ToUpperInvariant();
            var vehicle = await uow.Vehicles.GetByRegistrationAsync(reg, ct)
                ?? throw new VehicleNotFoundException(reg);
            return mapper.Map<VehicleDto>(vehicle);
        }
    }
}
