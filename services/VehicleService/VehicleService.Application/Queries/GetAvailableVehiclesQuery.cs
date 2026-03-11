using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using VehicleService.Application.DTOs;
using VehicleService.Domain.Interfaces;

namespace VehicleService.Application.Queries
{
    public record GetAvailableVehiclesQuery : IRequest<IEnumerable<AvailableVehicleDto>>;

    public class GetAvailableVehiclesQueryHandler(IUnitOfWork uow, IMapper mapper)
        : IRequestHandler<GetAvailableVehiclesQuery, IEnumerable<AvailableVehicleDto>>
    {
        public async Task<IEnumerable<AvailableVehicleDto>> Handle(
            GetAvailableVehiclesQuery q, CancellationToken ct)
        {
            var vehicles = await uow.Vehicles.GetAvailableAsync(ct);
            return mapper.Map<IEnumerable<AvailableVehicleDto>>(vehicles);
        }
    }
}
