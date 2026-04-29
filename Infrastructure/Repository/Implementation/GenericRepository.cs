using FinalProjectFlightManagement.Infrastructure.Data;
using FinalProjectFlightManagement.Repository.Interface;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;
namespace FinalProjectFlightManagement.Repository.Implementation
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly FLightContext _context;
        protected readonly DbSet<T> _dbset;
        public GenericRepository(FLightContext context)
        {
            _context = context;
            _dbset = context.Set<T>();
        }
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _dbset.ToListAsync();
        }
        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbset.FindAsync(id);
        }
        public async Task<T> UpdateAsync(T entity)
        {
            _dbset.Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _dbset.FindAsync(id);
            if(entity == null)
            {
                return false;
            }
            _dbset.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> ExistsAsync(int id)
        {
            var entity = await _dbset.FindAsync(id);
            return entity != null;
        }
        public async Task<T> AddAsync(T entity)
        {
            await _dbset.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
    }
}