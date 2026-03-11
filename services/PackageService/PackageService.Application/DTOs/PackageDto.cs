using PackageService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Application.DTOs
{

    public record PackageDto(
        Guid Id,
        string Name,
        string Description,
        string TrackingNumber,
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
        decimal OfferDiscountPercent,
        decimal DeliveryCost,
        decimal FinalCost,
        decimal VolumetricWeight,
        decimal BillableWeight,
        PackageStatus Status,
        // string StatusDisplay,
        string? Notes,
        DateTime? EstimatedDelivery,
        DateTime? ActualDelivery,
        DateTime CreatedAt,
        DateTime? UpdatedAt,
        IEnumerable<PackageStatusHistoryDto> StatusHistory
    );

    //public record PackageSummaryDto(
    //    Guid Id,
    //    string Name,
    //    string TrackingNumber,
    //    PackageStatus Status,
    //    // string StatusDisplay,
    //    string SenderName,
    //    string RecipientName,
    //    decimal FinalCost,
    //    decimal BillableWeight,
    //    DateTime? EstimatedDelivery,
    //    DateTime CreatedAt
    //);

    public record PackageStatusHistoryDto(
        Guid Id,
        PackageStatus Status,
        // string StatusDisplay,
        string Reason,
        DateTime ChangedAt
    );

}
