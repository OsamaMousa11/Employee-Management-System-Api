using AutoMapper;
using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.DTO.CityDTO;
using Employee_Management_System_Core.DTO.CountryDto;
using Employee_Management_System_Core.DTO.CountryDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.MappingProfile
{
    public class CountryConfig:Profile
    {
        public CountryConfig() {
            // Add
            CreateMap<CountryAddRequest, Country>();

            // Update
            CreateMap<CountryUpdateRequest, Country>();

            // Response
            CreateMap<Country, CountryResponse>();
        }
    }
}
