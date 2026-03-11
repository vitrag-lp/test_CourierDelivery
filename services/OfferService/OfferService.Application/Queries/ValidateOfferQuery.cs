using AutoMapper;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using OfferService.Application.DTOs;
using OfferService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OfferService.Application.Queries
{
    public record ValidateOfferQuery(
      string OfferCode,
      decimal Weight,
      decimal Distance
  ) : IRequest<OfferValidationResponseDto>;

    // ─── Validator ────────────────────────────────────────────────────────────────
    public class ValidateOfferQueryValidator : AbstractValidator<ValidateOfferQuery>
    {
        public ValidateOfferQueryValidator()
        {
            RuleFor(x => x.OfferCode).NotEmpty().MaximumLength(50);
            RuleFor(x => x.Weight).GreaterThan(0).LessThanOrEqualTo(1000)
                .WithMessage("Weight must be between 0 and 1000 kg.");
            RuleFor(x => x.Distance).GreaterThan(0).LessThanOrEqualTo(20000)
                .WithMessage("Distance must be between 0 and 20 000 km.");
        }
    }

    // ─── Handler ─────────────────────────────────────────────────────────────────
    public class ValidateOfferQueryHandler(
        IUnitOfWork uow,
        IMapper mapper,
        ILogger<ValidateOfferQueryHandler> logger)
        : IRequestHandler<ValidateOfferQuery, OfferValidationResponseDto>
    {
        public async Task<OfferValidationResponseDto> Handle(
            ValidateOfferQuery query, CancellationToken ct)
        {
            var code = query.OfferCode.Trim().ToUpperInvariant();
            var offer = await uow.Offers.GetByCodeAsync(code, ct);

            if (offer is null)
            {
                logger.LogWarning("Offer code '{Code}' not found — returning 0% discount", code);
                return new OfferValidationResponseDto(false, code, 0m, $"Offer code '{code}' does not exist.");
            }

            var result = offer.Validate(query.Weight, query.Distance);

            return mapper.Map<OfferValidationResponseDto>(result);
        }
    }
}
