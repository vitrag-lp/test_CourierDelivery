using AutoMapper;
using Common.Exceptions;
using FluentValidation;
using MediatR;
using PackageService.Application.DTOs;
using PackageService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Application.Queries
{
    public record GetPackageByTrackingNumberQuery(string TrackingNumber) : IRequest<PackageDto>;

    public class GetPackageByTrackingNumberQueryValidator : AbstractValidator<GetPackageByTrackingNumberQuery>
    {
        public GetPackageByTrackingNumberQueryValidator() => RuleFor(x => x.TrackingNumber).NotEmpty();
    }

    public class GetPackageByTrackingNumberQueryHandler(IUnitOfWork uow, IMapper mapper)
        : IRequestHandler<GetPackageByTrackingNumberQuery, PackageDto>
    {
        public async Task<PackageDto> Handle(GetPackageByTrackingNumberQuery q, CancellationToken ct)
        {
            var pkg = await uow.Packages.GetByTrackingNumberAsync(q.TrackingNumber, ct)
                ?? throw new PackageNotFoundException(q.TrackingNumber);
            return mapper.Map<PackageDto>(pkg);
        }
    }
}
