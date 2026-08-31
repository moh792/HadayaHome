using Data;
using HadayaModels;
using Repository;
namespace Interfaces
{
    public class WorkFlow : IWorkFlow
    {
        private readonly HadayaDbContext _context;
        public IGenericRepository<Product> product {get;}
        public IGenericRepository<Order> order {get;}
        public IGenericRepository<CartItems> cartItem {get;}
        public WorkFlow(HadayaDbContext context)
        {
            _context = context;
            product = new GenericRepository<Product>(_context);
            order = new GenericRepository<Order>(_context);
            cartItem = new GenericRepository<CartItems>(_context);
        }

        public Task SavechangesAsync()
        {
            return _context.SaveChangesAsync();
        }

        public void Dispose()
    {
        _context.Dispose();
    }
    }
}