using AutoMapper;
using Common.Exceptions;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using PackageService.Application.DTOs;
using PackageService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Application.Commands
{
    public record UpdatePackageCommand(
     Guid Id,
     string Name,
     string Description,
     decimal Weight,
     decimal Distance,
     decimal Length,
     decimal Width,
     decimal Height,
     decimal BaseDeliveryCost,
     string? OfferCode,
     string? Notes
 ) : IRequest<PackageDto>;

    public class UpdatePackageCommandValidator : AbstractValidator<UpdatePackageCommand>
    {
        public UpdatePackageCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
            RuleFor(x => x.Description).NotEmpty().MaximumLength(1000);
            RuleFor(x => x.Weight).GreaterThan(0).LessThanOrEqualTo(1000);
            RuleFor(x => x.Distance).GreaterThan(0).LessThanOrEqualTo(20000);
            RuleFor(x => x.Length).GreaterThan(0).LessThanOrEqualTo(500);
            RuleFor(x => x.Width).GreaterThan(0).LessThanOrEqualTo(500);
            RuleFor(x => x.Height).GreaterThan(0).LessThanOrEqualTo(500);
            RuleFor(x => x.BaseDeliveryCost).GreaterThanOrEqualTo(0);
        }
    }

    public class UpdatePackageCommandHandler(
        IUnitOfWork uow,
        IOfferServiceClient offerClient,
        IDeliveryServiceClient deliveryClient,
        IMapper mapper,
        ILogger<UpdatePackageCommandHandler> logger)
        : IRequestHandler<UpdatePackageCommand, PackageDto>
    {
        public async Task<PackageDto> Handle(UpdatePackageCommand cmd, CancellationToken ct)
        {
            var package = await uow.Packages.GetByIdAsync(cmd.Id, ct)
                ?? throw new PackageNotFoundException(cmd.Id);

            // Update core fields
            package.UpdateDetails(
                cmd.Name, cmd.Description,
                cmd.Weight, cmd.Distance,
                cmd.Length, cmd.Width, cmd.Height,
                cmd.BaseDeliveryCost, cmd.OfferCode, cmd.Notes);

            // Re-validate offer if provided
            if (!string.IsNullOrWhiteSpace(cmd.OfferCode))
            {
                var discount = await offerClient.ValidateOfferAsync(cmd.OfferCode, cmd.Weight, cmd.Distance, ct);
                package.ApplyOfferDiscount(discount);
            }

            // Recalculate delivery cost
            var costResult = await deliveryClient.CalculateDeliveryCostAsync(
                package.Id, cmd.Weight, cmd.Distance, cmd.BaseDeliveryCost, ct);
            package.ApplyDeliveryCost(costResult.Cost);

            uow.Packages.Update(package);
            await uow.SaveChangesAsync(ct);

            return mapper.Map<PackageDto>(package);
        }
    }
}
