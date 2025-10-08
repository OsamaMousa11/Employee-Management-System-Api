using AutoMapper;
using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.DTO.BranchsDto;
using Employee_Management_System_Core.DTO.BranchsDTO;
using Employee_Management_System_Core.DTO.DepartmentDTO;
using Employee_Management_System_Core.DTO.GeneralDepartmentDTO;



namespace Employee_Management_System_Core.MappingProfile
{
    public class DepartmentConfig:Profile
    {
        public DepartmentConfig()
        {

            // Add Request → Entity
            CreateMap<DepartmentAddRequest, Department>();

            // Update Request → Entity
            CreateMap<DepartmentUpdateRequest, Department>();

            // Entity → Response
            CreateMap<Department, DepartmentResponse>()
                .ForMember(dest => dest.GeneralDepartmentName, opt => opt.MapFrom(src => src.GeneralDepartment.name))
                .ForMember(dest => dest.GeneralDepartmentId, opt => opt.MapFrom(src => src.GeneralDepartmentId));
        }
    }
}
