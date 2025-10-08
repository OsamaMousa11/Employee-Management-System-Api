using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.Domain.IRepositoryContract;
using Employee_Management_System_infrastraction.Data;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Employee_Management_System_infrastraction.Repositoies
{
    public class BranchRepository : GenericRepository<Branch>,IBranchRepository
    {
        private readonly AppDbContext _db;
        public BranchRepository(AppDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<List<Branch>> GetAllAsync()
        {
            return await _db.Branches.Include(x=>x.Department).AsNoTracking().ToListAsync();
        }

        public async Task<Branch?> GetByIdAsync(Guid id)
        {
            return await _db.Branches.Include(c=>c.Department).FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<Branch?> GetByNameAsync(string name)
        {
            return await _db.Branches
                             .Include(b => b.Department)
                             .FirstOrDefaultAsync(b => b.name == name);
        }

    
    }
}
