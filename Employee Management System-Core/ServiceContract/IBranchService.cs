using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.Domain.IRepositoryContract;
using Employee_Management_System_Core.DTO.BranchsDto;
using Employee_Management_System_Core.DTO.BranchsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.ServiceContract
{
    public interface IBranchService
    {
        Task<BranchResponse> CreateBranchAsync(BranchAddRequest request);
        Task<BranchResponse?> GetBranchByIdAsync(Guid id);
        Task<List<BranchResponse>> GetAllBranchesAsync();
        Task<BranchResponse> UpdateBranchAsync(BranchUpdateRequest Updaterequest);
        Task<bool> DeleteBranchAsync(Guid id);

        Task<bool> CheckNameExistsAsync(string name);
        
     
    }
}
