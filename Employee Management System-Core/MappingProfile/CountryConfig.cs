using AutoMapper;
using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.DTO.CityDTO;

using Employee_Management_System_Core.DTO.CountryDTO;
using System;


namespace Employee_Management_System_Core.MappingProfile
{
    public class CountryConfig:Profile
    {
        public CountryConfig() {
        
            CreateMap<CountryAddRequest, Country>()
                .ForMember(dest => dest.Cities, opt => opt.Ignore()); 

          
            CreateMap<CountryUpdateRequest, Country>()
                .ForMember(dest => dest.Cities, opt => opt.Ignore()); 

            
            CreateMap<Country, CountryResponse>();
        }
    }
}
