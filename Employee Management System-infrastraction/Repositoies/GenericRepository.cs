using Employee_Management_System_Core.Domain.Entites;
using Employee_Management_System_Core.Domain.IRepositoryContract;
using Employee_Management_System_infrastraction.Data;
using Microsoft.EntityFrameworkCore;

namespace Employee_Management_System_infrastraction.Repositoies
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        private readonly AppDbContext _db;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(AppDbContext db)
        {
            _db = db;
            _dbSet = _db.Set<T>();
        }

        public async Task<T> CreateAsync(T model)
        {
            await _dbSet.AddAsync(model);
            await SaveAsync();
            return model;

        }

        public async Task<bool> DeleteAsync(T model)
        {
            if (model == null)
                return false;

            _dbSet.Remove(model);
            await SaveAsync();
            return true;
        }

        public async Task<bool> DeleteByIdAsync(Guid id)
        {
            var entity = await _dbSet.FindAsync(id);
            if (entity == null)
                return false;

            _dbSet.Remove(entity);
            await SaveAsync();
            return true;
        }

       

        public async Task<T> UpdateAsync(T model)
        {
            var existingEntity = await _dbSet.FindAsync(model.Id);

            if (existingEntity == null)
                throw new KeyNotFoundException($"{typeof(T).Name} not found");

            _db.Entry(existingEntity).CurrentValues.SetValues(model);
            await SaveAsync();

            return existingEntity;
        }

        public async Task SaveAsync()
        {
            await _db.SaveChangesAsync();
        }
    }
}
