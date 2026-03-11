using MediatR;
using PackageService.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Application.Commands
{
    public class CreatePackageCommand : IRequest<PackageDto>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Weight { get; set; }
        public decimal Length { get; set; }
        public decimal Width { get; set; }
        public decimal Height { get; set; }
        public string SenderName { get; set; }
        public string SenderAddress { get; set; }
        public string RecipientName { get; set; }
        public string RecipientAddress { get; set; }
        public decimal DeclaredValue { get; set; }
        public string? Notes { get; set; }
        public DateTime? EstimatedDelivery { get; set; }
        public decimal Distance { get; set; }
        public decimal BaseDeliveryCost { get; set; }
        public string? OfferCode { get; set; }
    }
}
