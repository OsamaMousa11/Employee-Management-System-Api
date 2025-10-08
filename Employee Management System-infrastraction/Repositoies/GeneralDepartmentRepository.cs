using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.Domain.IRepositoryContract;
using Employee_Management_System_infrastraction.Data;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System_infrastraction.Repositoies
{
    public class GeneralDepartmentRepository : GenericRepository<GeneralDepartment>, IGenealDepartment
    {
         private readonly AppDbContext _db;
        public GeneralDepartmentRepository(AppDbContext db) : base(db)
        {
            _db = db;
        }

        public   async Task<List<GeneralDepartment>> GetAllAsync()
        {
        return await _db.GeneralDepartments.AsNoTracking().ToListAsync();
        }

        public  async Task<GeneralDepartment?> GetByIdAsync(Guid id)
        {
           return await _db.GeneralDepartments.AsNoTracking().FirstOrDefaultAsync(g => g.Id == id);
        }
    }
}
