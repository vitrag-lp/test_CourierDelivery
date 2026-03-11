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
    public record GetVehicleHistoryQuery(Guid VehicleId) : IRequest<IEnumerable<VehicleAvailabilityHistoryDto>>;

    public class GetVehicleHistoryQueryHandler(IUnitOfWork uow, IMapper mapper)
        : IRequestHandler<GetVehicleHistoryQuery, IEnumerable<VehicleAvailabilityHistoryDto>>
    {
        public async Task<IEnumerable<VehicleAvailabilityHistoryDto>> Handle(
            GetVehicleHistoryQuery q, CancellationToken ct)
        {
            var vehicle = await uow.Vehicles.GetByIdAsync(q.VehicleId, ct)
                ?? throw new VehicleNotFoundException(q.VehicleId);
            return mapper.Map<IEnumerable<VehicleAvailabilityHistoryDto>>(vehicle.History);
        }
    }

}
