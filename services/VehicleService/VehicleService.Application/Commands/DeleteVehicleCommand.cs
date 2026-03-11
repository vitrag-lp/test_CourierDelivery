using Common.Extensions;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;
using VehicleService.Domain.Interfaces;

namespace VehicleService.Application.Commands
{
    public record DeleteVehicleCommand(Guid Id) : IRequest;

    public class DeleteVehicleCommandHandler(IUnitOfWork uow)
        : IRequestHandler<DeleteVehicleCommand>
    {
        public async Task Handle(DeleteVehicleCommand cmd, CancellationToken ct)
        {
            var vehicle = await uow.Vehicles.GetByIdAsync(cmd.Id, ct)
                ?? throw new VehicleNotFoundException(cmd.Id);
            vehicle.SoftDelete();
            uow.Vehicles.Remove(vehicle);
            await uow.SaveChangesAsync(ct);
        }
    }
}
