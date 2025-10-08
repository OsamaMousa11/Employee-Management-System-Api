using AutoMapper;
using Employee_Management_System_Core.Domain.Entites;

using Employee_Management_System_Core.DTO.TwonDto;
using Employee_Management_System_Core.DTO.TwonDTO;


namespace Employee_Management_System_Core.MappingProfile
{
    public class TwonConfig:Profile
    {
        public TwonConfig()
        {
            CreateMap<TwonAddRequest, Town>();

            CreateMap<TwonUpdateRequest, Town>();

            CreateMap<Town, TwonResponse>()
                .ForMember(dest => dest.CityName, opt => opt.MapFrom(src => src.City.name))
                .ForMember(dest => dest.CityId, opt => opt.MapFrom(src => src.CityId));
        }

    }
}
