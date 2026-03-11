using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using PackageService.Application.DTOs;
using PackageService.Domain.Entities;
using PackageService.Domain.Interfaces;

namespace PackageService.Application.Commands
{
    public class CreatePackageCommandHandler : IRequestHandler<CreatePackageCommand, PackageDto>
    {
        private readonly IUnitOfWork uow;
        private readonly IMapper mapper;
        private readonly IOfferServiceClient offerClient;
        private readonly IDeliveryServiceClient deliveryClient;
        private readonly ILogger<CreatePackageCommandHandler> logger;

        public CreatePackageCommandHandler(IUnitOfWork _uow,
    IOfferServiceClient _offerClient,
    IDeliveryServiceClient _deliveryClient,
    IMapper _mapper,
    ILogger<CreatePackageCommandHandler> _logger)
        {
            uow = _uow;
            mapper = _mapper;
            logger = _logger;
            offerClient = _offerClient;
            deliveryClient = _deliveryClient;
        }

        public async Task<PackageDto> Handle(CreatePackageCommand cmd, CancellationToken ct)
        {
            var package = Package.Create(
           cmd.Name, cmd.Description,
           cmd.Weight, cmd.Distance,
           cmd.Length, cmd.Width, cmd.Height,
           cmd.SenderName, cmd.SenderAddress,
           cmd.RecipientName, cmd.RecipientAddress,
           cmd.BaseDeliveryCost,
           cmd.OfferCode, cmd.Notes);

            // Offer Service: validate offer code & get discount
            if (!string.IsNullOrWhiteSpace(cmd.OfferCode))
            {
                var discount = await offerClient.ValidateOfferAsync(
                    cmd.OfferCode, cmd.Weight, cmd.Distance, ct);
                package.ApplyOfferDiscount(discount);
            }

            // Delivery Service: calculate delivery cost
            var costResult = await deliveryClient.CalculateDeliveryCostAsync(
                package.Id, cmd.Weight, cmd.Distance, cmd.BaseDeliveryCost, ct);

            // Delivery Service: schedule delivery (vehicle availability)
            var scheduleResult = await deliveryClient.ScheduleDeliveryAsync(
                package.Id, cmd.Weight, cmd.Distance, ct);

            package.ApplyDeliveryCost(costResult.Cost, scheduleResult.EstimatedDelivery);

            await uow.Packages.AddAsync(package);
            await uow.SaveChangesAsync();

            return mapper.Map<PackageDto>(package);
        }
    }
}
