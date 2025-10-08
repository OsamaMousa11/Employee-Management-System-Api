using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.Domain.IRepositoryContract;
using Employee_Management_System_infrastraction.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_infrastraction.Repositoies
{
    public class EmployeeRepository : GenericRepository<Employee>, IEmployeeRepository
    {
        private AppDbContext _db;

        public EmployeeRepository(AppDbContext db) : base(db)
        {
            _db = db;
        }

        public async  Task<List<Employee>> GetAllAsync()
        {
            return await _db.Employees
                .Include(e => e.Branch)
                .Include(e => e.Department)
                .Include(e => e.Town)
                .Include(e => e.GeneralDepartment)
                .AsNoTracking()
                .ToListAsync();
        }

       

        public async Task<Employee?> GetByIdAsync(Guid id)
        {
         return  await _db.Employees
                .Include(e => e.Branch)
                .Include(e => e.Department)
                .Include(e => e.Town)
                .Include(e => e.GeneralDepartment)
                .FirstOrDefaultAsync(e => e.Id == id);
        }
    }
}

