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
        Task<TwonResponse> CreateTwonAsync(TwonAddRequest? request);
        Task<TwonResponse?> GetTwonByIdAsync(Guid id);
        Task<List<TwonResponse>> GetAllTwonsAsync();
        Task<TwonResponse> UpdateTwonAsync(TwonUpdateRequest? Updaterequest);
        Task<bool> CheckNameExistsAsync(string name);
        Task<bool> DeleteTwonAsync(Guid id);
    }
}
