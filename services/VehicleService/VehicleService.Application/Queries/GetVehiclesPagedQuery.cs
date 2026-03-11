using AutoMapper;
using FluentValidation;
using MediatR;
using SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;
using VehicleService.Application.DTOs;
using VehicleService.Domain.Enums;
using VehicleService.Domain.Interfaces;

namespace VehicleService.Application.Queries
{
    public record GetVehiclesPagedQuery(
       int PageNumber = 1,
       int PageSize = 20,
       VehicleStatus? Status = null,
       VehicleType? Type = null,
       string? Search = null
   ) : IRequest<PagedResult<VehicleDto>>;

    public class GetVehiclesPagedQueryValidator : AbstractValidator<GetVehiclesPagedQuery>
    {
        public GetVehiclesPagedQueryValidator()
        {
            RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        }
    }

    public class GetVehiclesPagedQueryHandler(IUnitOfWork uow, IMapper mapper)
        : IRequestHandler<GetVehiclesPagedQuery, PagedResult<VehicleDto>>
    {
        public async Task<PagedResult<VehicleDto>> Handle(
            GetVehiclesPagedQuery q, CancellationToken ct)
        {
            var (items, total) = await uow.Vehicles.GetPagedAsync(
                q.PageNumber, q.PageSize, q.Status, q.Type, q.Search, ct);

            var dtos = mapper.Map<IEnumerable<VehicleDto>>(items);
            var totalPages = (int)Math.Ceiling(total / (double)q.PageSize);

            return new PagedResult<VehicleDto>(
                dtos, total, q.PageNumber, q.PageSize, totalPages,
                q.PageNumber > 1,
                q.PageNumber < totalPages); 
        }
    }
}
