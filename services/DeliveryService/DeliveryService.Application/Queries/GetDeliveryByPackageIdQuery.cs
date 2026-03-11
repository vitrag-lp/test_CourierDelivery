using AutoMapper;
using Common.Extensions;
using DeliveryService.Application.DTOs;
using DeliveryService.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Application.Queries
{
    public record GetDeliveryByPackageIdQuery(Guid PackageId) : IRequest<DeliveryRecordDto>;

    public class GetDeliveryByPackageIdQueryHandler(IUnitOfWork uow, IMapper mapper)
        : IRequestHandler<GetDeliveryByPackageIdQuery, DeliveryRecordDto>
    {
        public async Task<DeliveryRecordDto> Handle(
            GetDeliveryByPackageIdQuery q, CancellationToken ct)
        {
            var record = await uow.Deliveries.GetByPackageIdAsync(q.PackageId, ct)
                ?? throw new DeliveryRecordNotFoundException(q.PackageId);
            return mapper.Map<DeliveryRecordDto>(record);
        }
    }
}
