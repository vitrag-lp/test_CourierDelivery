using AutoMapper;
using PackageService.Application.DTOs;
using PackageService.Domain.Entities;
using PackageService.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace PackageService.Application.Mappings
{
    public class PackageMappingProfile : Profile
    {
        public PackageMappingProfile()
        {
            CreateMap<Package, PackageDto>()
                 // .ForMember(d => d.StatusDisplay, o => o.MapFrom(s => Enum.GetName(typeof(PackageStatus), s.Status)))
                .ForMember(d => d.VolumetricWeight, o => o.MapFrom(s => s.VolumetricWeight()))
                .ForMember(d => d.BillableWeight, o => o.MapFrom(s => s.BillableWeight()))
                .ForMember(d => d.StatusHistory, o => o.MapFrom(s => s.StatusHistory)); 

            CreateMap<PackageStatusHistory, PackageStatusHistoryDto>();
            //.ForMember(d => d.StatusDisplay, o => o.MapFrom(s => Enum.GetName(typeof(PackageStatus), s.Status)));
        }
    }
}
