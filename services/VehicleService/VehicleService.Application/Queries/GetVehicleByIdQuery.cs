using AutoMapper;
using Common.Extensions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using VehicleService.Application.DTOs;
using VehicleService.Domain.Interfaces;

namespace VehicleService.Application.Queries
{
    public record GetVehicleByIdQuery(Guid Id) : IRequest<VehicleDto>;

    public class GetVehicleByIdQueryHandler(IUnitOfWork uow, IMapper mapper)
        : IRequestHandler<GetVehicleByIdQuery, VehicleDto>
    {
        public async Task<VehicleDto> Handle(GetVehicleByIdQuery q, CancellationToken ct)
        {
            var vehicle = await uow.Vehicles.GetByIdAsync(q.Id, ct)
                ?? throw new VehicleNotFoundException(q.Id);
            return mapper.Map<VehicleDto>(vehicle);
        }
    }
}
