using Employee_Management_System_Core.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.Domain.IRepositoryContract
{
    public interface IBranchRepository: IGenericRepository<Branch>
    {
        Task<Branch?> GetByNameAsync(string name);
        Task<Branch?> GetByIdAsync(Guid id);
        Task<List<Branch>> GetAllAsync();



    }
}
