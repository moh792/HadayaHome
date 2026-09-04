using Data;
using HadayaModels;
using Repository;

namespace Interfaces
{
    public class WorkFlow : IWorkFlow
    {
        private readonly HadayaDbContext _context;

        public IGenericRepository<Product> product { get; }
        public IOrderRepository order { get; }
        public ICartItemRepository CartItem { get; }

        public WorkFlow(HadayaDbContext context)
        {
            _context = context;
            product = new GenericRepository<Product>(_context);
            order = new OrderRepository(_context);
            CartItem = new CartItemRepository(_context);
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