using Interfaces;
using Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
namespace Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T: class
    {
        protected readonly HadayaDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public GenericRepository(HadayaDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }
        public async Task<T?> GetByPublicIdAsync(Expression<Func<T,bool>> publicId)
        {
            return await _dbSet.FirstOrDefaultAsync(publicId);
        }
        public async Task<IEnumerable<T>> ListAllAsync()
        {
            return await _dbSet.ToListAsync();
        }
        public async Task<T> AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
            return entity;
        }
        public async void UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
        }
        public async void DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
        }
        public async Task<bool> ExistsAsync(int id)
        {
            var entity = await _dbSet.FindAsync(id);
            return entity != null;
        }
    }
    }
