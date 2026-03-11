using MediatR;
using PackageService.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace PackageService.Application.Queries
{
    public class GetPackageByIdQuery : IRequest<PackageDto>
    {
        public Guid Id { get; set; }
        public GetPackageByIdQuery(Guid Id)
        {
            this.Id = Id;
        }
    }
}
