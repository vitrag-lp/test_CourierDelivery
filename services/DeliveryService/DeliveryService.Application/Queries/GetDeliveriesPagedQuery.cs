using AutoMapper;
using DeliveryService.Application.DTOs;
using DeliveryService.Domain.Enums;
using DeliveryService.Domain.Interfaces;
using FluentValidation;
using MediatR;
using SharedKernel;

namespace DeliveryService.Application.Queries
{
    public record GetDeliveriesPagedQuery(
       int PageNumber = 1,
       int PageSize = 20,
       DeliveryStatus? Status = null,
       Guid? VehicleId = null
   ) : IRequest<PagedResult<DeliveryRecordDto>>;

    public class GetDeliveriesPagedQueryValidator : AbstractValidator<GetDeliveriesPagedQuery>
    {
        public GetDeliveriesPagedQueryValidator()
        {
            RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        }
    }

    public class GetDeliveriesPagedQueryHandler(IUnitOfWork uow, IMapper mapper)
        : IRequestHandler<GetDeliveriesPagedQuery, PagedResult<DeliveryRecordDto>>
    {
        public async Task<PagedResult<DeliveryRecordDto>> Handle(
            GetDeliveriesPagedQuery q, CancellationToken ct)
        {
            var (items, total) = await uow.Deliveries.GetPagedAsync(
                q.PageNumber, q.PageSize, q.Status, q.VehicleId, ct);

            var dtos = mapper.Map<IEnumerable<DeliveryRecordDto>>(items);
            var totalPages = (int)Math.Ceiling(total / (double)q.PageSize);

            return new PagedResult<DeliveryRecordDto>(
                dtos, total, q.PageNumber, q.PageSize,
                totalPages,
                q.PageNumber > 1,
                q.PageNumber < totalPages);
        }
    }

}
