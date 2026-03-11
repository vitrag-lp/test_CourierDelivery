using PackageService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Application.Request
{
    public record CreatePackageRequest(
        string Name,
        string Description,
        decimal Weight,
        decimal Distance,
        decimal Length,
        decimal Width,
        decimal Height,
        string SenderName,
        string SenderAddress,
        string RecipientName,
        string RecipientAddress,
        decimal BaseDeliveryCost,
        string? OfferCode,
        string? Notes
    );

    public record UpdatePackageRequest(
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
    );

    public record UpdatePackageStatusRequest(
        PackageStatus NewStatus,
        string Reason
    );
}
