using Employee_Management_System_Core.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_Core.Domain.IRepositoryContract
{
    public interface ITwonRepository: IGenericRepository<Town>
    {
        Task<Town?> GetByIdAsync(Guid id);

        Task<List<Town>> GetAllAsync();

    }
}
