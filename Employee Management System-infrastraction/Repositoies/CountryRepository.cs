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
    public class CountryRepository: GenericRepository<Country>, ICountryRepository
    {  private readonly AppDbContext _db;
        public CountryRepository(AppDbContext db) : base(db)
        {
            _db = db;
        }

        public async  Task<List<Country>> GetAllAsync()
        {
           return await  _db.Countries.AsNoTracking().ToListAsync();
        }

        public async Task<Country?> GetByIdAsync(Guid id)
        {
            return await _db.Countries.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        }
    }
   
}
