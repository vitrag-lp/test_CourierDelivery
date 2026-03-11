using AutoMapper;
using FluentValidation;
using MediatR;
using OfferService.Application.DTOs;
using OfferService.Domain.Interfaces;
using SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace OfferService.Application.Queries
{
    public record GetOffersPagedQuery(
     int PageNumber = 1,
     int PageSize = 20,
     bool? ActiveOnly = null,
     string? Search = null
 ) : IRequest<PagedResult<OfferDto>>;

    public class GetOffersPagedQueryValidator : AbstractValidator<GetOffersPagedQuery>
    {
        public GetOffersPagedQueryValidator()
        {
            RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        }
    }

    public class GetOffersPagedQueryHandler(IUnitOfWork uow, IMapper mapper)
        : IRequestHandler<GetOffersPagedQuery, PagedResult<OfferDto>>
    {
        public async Task<PagedResult<OfferDto>> Handle(GetOffersPagedQuery q, CancellationToken ct)
        {
            var (items, total) = await uow.Offers.GetPagedAsync(
                q.PageNumber, q.PageSize, q.ActiveOnly, q.Search, ct);

            var dtos = mapper.Map<IEnumerable<OfferDto>>(items);
            var totalPages = (int)Math.Ceiling(total / (double)q.PageSize);

            return new PagedResult<OfferDto>(
                dtos, total, q.PageNumber, q.PageSize,
                totalPages,
                q.PageNumber > 1,
                q.PageNumber < totalPages);
        }
    }
}
