using Employee_Management_System_Core.DTO.BranchsDto;
using Employee_Management_System_Core.DTO.BranchsDTO;
using Employee_Management_System_Core.DTO.TwonDto;
using Employee_Management_System_Core.DTO.TwonDTO;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Employee_Management_System_Core.DTO.GeneralDepartmentDTO;

namespace Employee_Management_System_Core.ServiceContract
{
    public interface ITwonService
    {
        Task<GeneralDepartmentResponse> CreateTwonAsync(TwonAddRequest? request);
        Task<GeneralDepartmentResponse?> GetTwonByIdAsync(Guid id);
        Task<List<GeneralDepartmentResponse>> GetAllTwonsAsync();
        Task<GeneralDepartmentResponse> UpdateTwonAsync(TwonUpdateRequest? Updaterequest);
        Task<bool> DeleteTwonAsync(Guid id);
    }
}
