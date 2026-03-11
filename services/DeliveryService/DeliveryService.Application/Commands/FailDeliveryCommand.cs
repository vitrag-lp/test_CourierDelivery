using AutoMapper;
using Common.Extensions;
using DeliveryService.Application.DTOs;
using DeliveryService.Domain.Interfaces;
using FluentValidation;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Application.Commands
{
    public record FailDeliveryCommand(Guid DeliveryId, string Reason) : IRequest<DeliveryRecordDto>;

    public class FailDeliveryCommandValidator : AbstractValidator<FailDeliveryCommand>
    {
        public FailDeliveryCommandValidator()
        {
            RuleFor(x => x.DeliveryId).NotEmpty();
            RuleFor(x => x.Reason).NotEmpty().MaximumLength(500);
        }
    }

    public class FailDeliveryCommandHandler(IUnitOfWork uow, IMapper mapper)
        : IRequestHandler<FailDeliveryCommand, DeliveryRecordDto>
    {
        public async Task<DeliveryRecordDto> Handle(FailDeliveryCommand cmd, CancellationToken ct)
        {
            var record = await uow.Deliveries.GetByIdAsync(cmd.DeliveryId, ct)
                ?? throw new DeliveryRecordNotFoundException(cmd.DeliveryId);
            record.MarkFailed(cmd.Reason);
            uow.Deliveries.Update(record);
            await uow.SaveChangesAsync(ct);
            return mapper.Map<DeliveryRecordDto>(record);
        }
    }

}
