using AutoMapper;
using DeliveryService.Application.DTOs;
using DeliveryService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace DeliveryService.Application.Mappings
{
    public class DeliveryMappingProfile : Profile
    {
        public DeliveryMappingProfile()
        {
            CreateMap<DeliveryRecord, DeliveryRecordDto>();
        }
    }
}
