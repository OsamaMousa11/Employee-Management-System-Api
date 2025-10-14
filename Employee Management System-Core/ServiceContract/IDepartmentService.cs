using Employee_Management_System_Core.DTO.BranchsDto;
using Employee_Management_System_Core.DTO.CityDTO;
using Employee_Management_System_Core.DTO.DepartmentDTO;
using Employee_Management_System_Core.DTO.GeneralDepartmentDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.ServiceContract
{
    public interface IDepartmentService
    {
        Task<DepartmentResponse> CreateDepartmentAsync(DepartmentAddRequest? request);
        Task<DepartmentResponse?> GetDepartmentyIdAsync(Guid id);
        Task<List<DepartmentResponse>> GetAllDepartmentAsync();
        Task<DepartmentResponse> UpdateDepartmentAsync(DepartmentUpdateRequest? Updaterequest);
        Task<bool> CheckNameExistsAsync(string name);
        Task<bool> DeleteDepartmentAsync(Guid id);
    }
}
