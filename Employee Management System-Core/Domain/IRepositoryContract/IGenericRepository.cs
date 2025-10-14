using Employee_Management_System_Core.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;


namespace Employee_Management_System_Core.Domain.IRepositoryContract
{
    public  interface IGenericRepository<T> where T : BaseEntity
    {

        Task<T> CreateAsync(T model);
        Task<T> UpdateAsync(T model);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
        Task<bool> DeleteAsync(T model);
     
    }
}
