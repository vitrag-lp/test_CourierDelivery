using AutoMapper;
using Common.Extensions;
using MediatR;
using OfferService.Application.DTOs;
using OfferService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace OfferService.Application.Queries
{
    public record GetOfferByIdQuery(Guid Id) : IRequest<OfferDto>;

    public class GetOfferByIdQueryHandler(IUnitOfWork uow, IMapper mapper)
        : IRequestHandler<GetOfferByIdQuery, OfferDto>
    {
        public async Task<OfferDto> Handle(GetOfferByIdQuery q, CancellationToken ct)
        {
            var offer = await uow.Offers.GetByIdAsync(q.Id, ct)
                ?? throw new OfferNotFoundException(q.Id);
            return mapper.Map<OfferDto>(offer);
        }
    }
}
