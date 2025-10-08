
using AutoMapper;
using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.DTO.CityDTO;
namespace Employee_Management_System_Core.MappingProfile
{
    public class CityConfig : Profile
    {
        public CityConfig()
        {

            CreateMap<CityAddRequest, City>();
            CreateMap<CityUpdateRequest, City>();
            CreateMap<City, CityResponse>()
                .ForMember(dest => dest.CountryName, opt => opt.MapFrom(src => src.Country.name))
                .ForMember(dest => dest.CountryId, opt => opt.MapFrom(src => src.CountryId));
        }
      
    }
}
