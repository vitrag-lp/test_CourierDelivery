using System;
using System.Collections.Generic;
using System.Text;

namespace OfferService.Application.DTOs
{
    public record OfferDto(
        Guid Id,
        string Code,
        string Name,
        string Description,
        decimal DiscountPercent,
        decimal MinWeight,
        decimal MaxWeight,
        decimal MinDistance,
        decimal MaxDistance,
        DateTime ValidFrom,
        DateTime? ValidTo,
        bool IsActive,
        DateTime CreatedAt,
        DateTime? UpdatedAt
    );

    public record OfferValidationResponseDto(
        bool IsValid,
        string OfferCode,
        decimal DiscountPercent,
        string? Message
    );

}
