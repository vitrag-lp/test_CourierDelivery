using AutoMapper;
using OfferService.Application.DTOs;
using OfferService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace OfferService.Application.Mappings
{
    public class OfferMappingProfile : Profile
    {
        public OfferMappingProfile()
        {
            CreateMap<Offer, OfferDto>();
            CreateMap<OfferValidationResult, OfferValidationResponseDto>();
        }
    }
}
