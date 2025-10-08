using AutoMapper;
using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.DTO.CountryDto;
using Employee_Management_System_Core.DTO.CountryDTO;
using Employee_Management_System_Core.DTO.GeneralDepartmentDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.MappingProfile
{
    public class GeneralDepartmentS:Profile
    {
        public GeneralDepartmentS()
        {
            CreateMap<GeneralDepartmentAddRequest, GeneralDepartment>().ReverseMap();
            CreateMap<GeneralDepartment, GeneralDepartmentResponse>().ReverseMap();


            CreateMap<GeneralDepartmentUpdateRequest, GeneralDepartment>().ReverseMap();
        }
    }
}
