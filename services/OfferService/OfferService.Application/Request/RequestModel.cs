using System;
using System.Collections.Generic;
using System.Text;

namespace OfferService.Application.Request
{
    public record ValidateOfferRequest(
        string OfferCode,
        decimal Weight,
        decimal Distance
    );

    public record CreateOfferRequest(
        string Code,
        string Name,
        string Description,
        decimal DiscountPercent,
        decimal MinWeight,
        decimal MaxWeight,
        decimal MinDistance,
        decimal MaxDistance,
        DateTime ValidFrom,
        DateTime? ValidTo
    );

    public record UpdateOfferRequest(
        string Name,
        string Description,
        decimal DiscountPercent,
        decimal MinWeight,
        decimal MaxWeight,
        decimal MinDistance,
        decimal MaxDistance,
        DateTime ValidFrom,
        DateTime? ValidTo
    );
}
