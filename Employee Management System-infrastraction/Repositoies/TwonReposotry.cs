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
    public class TwonReposotry : GenericRepository<Town>, ITwonRepository
    {
        private readonly AppDbContext _db;
        public TwonReposotry(AppDbContext db) : base(db)
        {
           _db= db;
        }

        public  async Task<List<Town>> GetAllAsync()
        {
            return await _db.Towns.Include(x=>x.City).AsNoTracking().ToListAsync();
        }

        public async  Task<Town?> GetByIdAsync(Guid id)
        {
            return await _db.Towns.Include(x=>x.City).AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
        }
    }
}
