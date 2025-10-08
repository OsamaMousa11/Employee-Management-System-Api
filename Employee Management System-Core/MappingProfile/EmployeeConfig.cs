using AutoMapper;
using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.DTO.EmployeeDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.MappingProfile
{
    public class EmployeeConfig:Profile
    {
        public EmployeeConfig()
        {
            CreateMap<EmployeeAddRequest, Employee>();
            CreateMap<EmployeeUpdateRequest, Employee>();
            CreateMap<Employee, EmployeeResponse>()
                .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch != null ? src.Branch.name : null))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department != null ? src.Department.name : null))
                .ForMember(dest => dest.TownName, opt => opt.MapFrom(src => src.Town != null ? src.Town.name : null))
                .ForMember(dest => dest.GeneralDepartmentName, opt => opt.MapFrom(src => src.GeneralDepartment != null ? src.GeneralDepartment.name : null));
        }
    }
}
