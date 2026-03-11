using AutoMapper;
using FluentValidation;
using MediatR;
using PackageService.Application.DTOs;
using PackageService.Domain.Enums;
using PackageService.Domain.Interfaces;
using SharedKernel;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Application.Queries
{
    public record GetPackagesPagedQuery(
    int PageNumber = 1,
    int PageSize = 20,
    PackageStatus? StatusFilter = null,
    string? SearchTerm = null
) : IRequest<PagedResult<PackageDto>>;

    public class GetPackagesPagedQueryValidator : AbstractValidator<GetPackagesPagedQuery>
    {
        public GetPackagesPagedQueryValidator()
        {
            RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).InclusiveBetween(1, 100);
        }
    }

    public class GetPackagesPagedQueryHandler(IUnitOfWork uow, IMapper mapper)
        : IRequestHandler<GetPackagesPagedQuery, PagedResult<PackageDto>>
    {
        public async Task<PagedResult<PackageDto>> Handle(GetPackagesPagedQuery q, CancellationToken ct)
        {
            var (items, total) = await uow.Packages.GetPagedAsync(
                q.PageNumber, q.PageSize, q.StatusFilter, q.SearchTerm, ct);

            var dtos = mapper.Map<IEnumerable<PackageDto>>(items);
            var totalPages = (int)Math.Ceiling(total / (double)q.PageSize);

            return new PagedResult<PackageDto>(
                dtos, total, q.PageNumber, q.PageSize,
                totalPages, q.PageNumber > 1, q.PageNumber < totalPages);
        }
    }
}
