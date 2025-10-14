using Employee_Management_System_Core.DTO.BranchsDto;
using Employee_Management_System_Core.DTO.GeneralDepartmentDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.ServiceContract
{
    public interface IGenealDepartmentService
    {
        Task<GeneralDepartmentResponse> CreateGeneralDepartmentAsync(GeneralDepartmentAddRequest? request);
        Task<GeneralDepartmentResponse?> GetGeneralDepartmentyIdAsync(Guid id);
        Task<List<GeneralDepartmentResponse>> GetAllGeneralDepartmentAsync();
        Task<GeneralDepartmentResponse> UpdateGeneralDepartmentAsync(GeneralDepartmentUpdateRequest? Updaterequest);
        Task<bool> CheckNameExistsAsync(string name);
        Task<bool> DeleteGeneralDepartmentAsync(Guid id);
    }
}
