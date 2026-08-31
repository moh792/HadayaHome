using System.Linq.Expressions;
namespace Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        public Task<T?> GetByPublicIdAsync(Expression<Func<T,bool>> publicId);
        public Task<IEnumerable<T>> ListAllAsync();
        public Task<T> AddAsync(T entity);
        public void UpdateAsync(T entity);
        public void DeleteAsync(T entity);
        public Task<bool> ExistsAsync(int id);
    }
}