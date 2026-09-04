using Data;
using HadayaModels;
using Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly HadayaDbContext _context;

        public OrderRepository(HadayaDbContext context)
        {
            _context = context;
        }

        public async Task<Order?> GetByOrderNumberAsync(string orderNumber)
        {
            return await _context.orders
                .Include(o => o.customer)
                .Include(o => o.cartItems)
                    .ThenInclude(ci => ci.product)
                .FirstOrDefaultAsync(o => o.orderNumber == orderNumber);
        }

        public async Task<IEnumerable<Order>> ListAllAsync()
        {
            return await _context.orders
                .Include(o => o.customer)
                .Include(o => o.cartItems)
                    .ThenInclude(ci => ci.product)
                .ToListAsync();
        }

        public async Task<Order> AddAsync(Order order)
        {
            await _context.orders.AddAsync(order);
            return order;
        }

        public Task DeleteAsync(Order order)
        {
            _context.orders.Remove(order);
            return Task.CompletedTask;
        }
    }
}
