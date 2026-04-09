using AutoMapper;
using Microsoft.Data.SqlClient;
using Regular_Api.Dto;
using Regular_Api.Models;

namespace Regular_Api.AutoMappers
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<BeerInsertDto, Beer>()
                .ForMember(dest => dest.BrandID,
                            opt=> opt.MapFrom(src=> src.Brand))
                .ForMember(dest => dest.Brand, 
                   opt => opt.Ignore());
            CreateMap<Beer, BeerDto>()
                .ForMember(dto => dto.Brand,
                            m=> m.MapFrom(b=> b.BrandID));
            
            CreateMap<BeerUpdateDto, Beer>()
                .ForMember(dest => dest.Brand, 
                   opt => opt.Ignore());

            
        }
        
    }
}