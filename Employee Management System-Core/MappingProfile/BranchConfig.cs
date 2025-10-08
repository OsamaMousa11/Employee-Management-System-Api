using AutoMapper;
using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.DTO.BranchsDto;
using Employee_Management_System_Core.DTO.BranchsDTO;
using Employee_Management_System_Core.DTO.CountryDto;
using Employee_Management_System_Core.DTO.CountryDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.MappingProfile
{
    public class BranchConfig:Profile
    {
        public BranchConfig()
        {

            // Add Request → Entity
            CreateMap<BranchAddRequest, Branch>();

            // Update Request → Entity
            CreateMap<BranchUpdateRequest, Branch>();

            // Entity → Response
            CreateMap<Branch, BranchResponse>()
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.name))
                .ForMember(dest => dest.DepartmentId, opt => opt.MapFrom(src => src.DepartmentId));
        }
        
    }
}
