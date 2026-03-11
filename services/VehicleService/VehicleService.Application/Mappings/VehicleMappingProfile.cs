using AutoMapper;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using VehicleService.Application.DTOs;
using VehicleService.Domain.Entities;
using VehicleService.Domain.Enums;

namespace VehicleService.Application.Mappings
{

    public class VehicleMappingProfile : Profile
    {
        public VehicleMappingProfile()
        {
            CreateMap<Vehicle, VehicleDto>()
                .ForMember(d => d.History, o => o.MapFrom(s => s.History));

            CreateMap<Vehicle, AvailableVehicleDto>()
                .ForMember(d => d.IsAvailable, o => o.MapFrom(s => s.IsAvailable));

            CreateMap<VehicleAvailabilityHistory, VehicleAvailabilityHistoryDto>();
        }
    }
}
