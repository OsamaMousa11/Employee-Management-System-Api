using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.Domain.IRepositoryContract;
using Employee_Management_System_infrastraction.Data;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1;

namespace Employee_Management_System_infrastraction.Repositoies
{
    public class CityRepository : GenericRepository<City>, ICityRepository
    {
        private readonly AppDbContext _db;

        public CityRepository(AppDbContext db) : base(db)
        {
            _db = db;
        }

        public async Task<List<City>> GetAllAsync()
        {
            return await _db.Cities.Include(x=>x.Country).AsNoTracking().ToListAsync();
        }

        public async Task<City> GetByIdAsync(Guid id)
        {
            return await _db.Cities.Include(c=>c.Country).AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
        }
    }
}
