using AutoMapper;
using Common.Extensions;
using DeliveryService.Application.DTOs;
using DeliveryService.Domain.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Application.Commands
{
    public record DispatchDeliveryCommand(Guid DeliveryId) : IRequest<DeliveryRecordDto>;

    public class DispatchDeliveryCommandHandler(IUnitOfWork uow, IMapper mapper)
        : IRequestHandler<DispatchDeliveryCommand, DeliveryRecordDto>
    {
        public async Task<DeliveryRecordDto> Handle(DispatchDeliveryCommand cmd, CancellationToken ct)
        {
            var record = await uow.Deliveries.GetByIdAsync(cmd.DeliveryId, ct)
                ?? throw new DeliveryRecordNotFoundException(cmd.DeliveryId);
            record.MarkDispatched();
            uow.Deliveries.Update(record);
            await uow.SaveChangesAsync(ct);
            return mapper.Map<DeliveryRecordDto>(record);
        }
    }
}
