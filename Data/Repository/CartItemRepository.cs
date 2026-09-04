using Data;
using HadayaModels;
using Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Repository
{
    public class CartItemRepository : ICartItemRepository
    {
        private readonly HadayaDbContext _context;

        public CartItemRepository(HadayaDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CartItems>> ListAllAsync()
        {
            return await _context.carItems
                .Include(ci => ci.order)
                .Include(ci => ci.product)
                .ToListAsync();
        }

        public async Task<CartItems?> GetByIdAsync(int id)
        {
            return await _context.carItems
                .Include(ci => ci.order)
                .Include(ci => ci.product)
                .FirstOrDefaultAsync(ci => ci.id == id);
        }

        public async Task<IEnumerable<CartItems>> GetByOrderIdAsync(int orderId)
        {
            return await _context.carItems
                .Include(ci => ci.order)
                .Include(ci => ci.product)
                .Where(ci => ci.OrderId == orderId)
                .ToListAsync();
        }

        public async Task<IEnumerable<CartItems>> GetByOrderNumberAsync(string orderNumber)
        {
            return await _context.carItems
                .Include(ci => ci.order)
                .Include(ci => ci.product)
                .Where(ci => ci.order != null && ci.order.orderNumber == orderNumber)
                .ToListAsync();
        }

        public async Task<CartItems> AddAsync(CartItems cartItem)
        {
            await _context.carItems.AddAsync(cartItem);
            return cartItem;
        }

        public async Task UpdateQuantityAsync(int id, int quantity)
        {
            var cartItem = await _context.carItems.FindAsync(id);
            if (cartItem == null)
                throw new InvalidOperationException("Cart item not found");

            cartItem.quantity = quantity;
        }

        public async Task DeleteAsync(int id)
        {
            var cartItem = await _context.carItems.FindAsync(id);
            if (cartItem != null)
            {
                _context.carItems.Remove(cartItem);
            }
        }
    }
}
