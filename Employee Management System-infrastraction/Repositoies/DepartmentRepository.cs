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
    public class DepartmentRepository:GenericRepository<Department>,IDepartmentRepository
    {
        private AppDbContext _db;

        public DepartmentRepository(AppDbContext db): base(db)
        {
            _db = db;
        }

        public  async Task<List<Department>> GetAllAsync()
        {
            return await _db.Departments.Include(x => x.GeneralDepartment).AsNoTracking().ToListAsync();
        }

        public Task<Department?> GetByIdAsync(Guid id)
        {
           return  _db.Departments.Include(x=>x.GeneralDepartment).AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);
        }

        public  async Task<Department> GetByNameAsync(string name)
        {
           return await _db.Departments.AsNoTracking().FirstOrDefaultAsync(d => d.name == name);
        }
    }

}

