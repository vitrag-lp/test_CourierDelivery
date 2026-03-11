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
    public record GetDeliveryByIdQuery(Guid Id) : IRequest<DeliveryRecordDto>;

    public class GetDeliveryByIdQueryHandler(IUnitOfWork uow, IMapper mapper)
        : IRequestHandler<GetDeliveryByIdQuery, DeliveryRecordDto>
    {
        public async Task<DeliveryRecordDto> Handle(GetDeliveryByIdQuery q, CancellationToken ct)
        {
            var record = await uow.Deliveries.GetByIdAsync(q.Id, ct)
                ?? throw new DeliveryRecordNotFoundException(q.Id);
            return mapper.Map<DeliveryRecordDto>(record);
        }
    }

}
