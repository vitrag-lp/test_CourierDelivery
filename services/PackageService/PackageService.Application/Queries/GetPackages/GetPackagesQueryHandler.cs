using AutoMapper;
using Common.Exceptions;
using MediatR;
using PackageService.Application.DTOs;
using PackageService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Application.Queries.GetPackages
{
    public class GetPackagesQueryHandler : IRequestHandler<GetPackageByIdQuery, PackageDto>
    {
        private readonly IUnitOfWork uow;
        private readonly IMapper mapper;

        public GetPackagesQueryHandler(IUnitOfWork _uow, IMapper _mapper)
        {
            uow = _uow;
            mapper = _mapper;
        }

        public async Task<PackageDto> Handle(GetPackageByIdQuery q, CancellationToken ct)
        {
            var pkg = await uow.Packages.GetByIdAsync(q.Id, ct)
                ?? throw new PackageNotFoundException(q.Id);
            return mapper.Map<PackageDto>(pkg);
        }
    }
}
