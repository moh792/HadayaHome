using DTOs;
using Interfaces;
using HadayaMapper;
using HadayaModels;

namespace Services
{
    public class CartItemService : ICartItemService
    {
        private readonly IWorkFlow _repo;

        public CartItemService(IWorkFlow repo)
        {
            _repo = repo;
        }

        public async Task<CartItemsResponseDto> GetCartItemByIdAsync(int id)
        {
            var cartItem = await _repo.cartItem.GetByPublicIdAsync(ci => ci.id == id);
            if (cartItem == null)
                throw new InvalidOperationException("Cart item not found");

            return CartItemMapper.ToDto(cartItem);
        }

        public async Task<IEnumerable<CartItemsResponseDto>> ListCartItemsByOrderAsync(string orderNumber)
        {
            var order = await _repo.order.GetByPublicIdAsync(o => o.orderNumber == orderNumber);
            if (order == null)
                throw new InvalidOperationException("Order not found");

            var cartItems = await _repo.cartItem.ListAllAsync();
            var orderCartItems = cartItems.Where(ci => ci.OrderId == order.id);
            return orderCartItems.Select(CartItemMapper.ToDto);
        }

        public async Task<IEnumerable<CartItemsResponseDto>> ListAllCartItemsAsync()
        {
            var cartItems = await _repo.cartItem.ListAllAsync();
            return cartItems.Select(CartItemMapper.ToDto);
        }

        public async Task CreateCartItemAsync(string productId, int quantity)
        {
            if (string.IsNullOrWhiteSpace(productId))
                throw new InvalidOperationException("Product id is required");

            if (quantity <= 0)
                throw new InvalidOperationException("Quantity must be greater than zero");

            var product = await _repo.product.GetByPublicIdAsync(p => p.ProductId == productId);
            if (product == null)
                throw new InvalidOperationException("Product not found");

            var existingOrder = (await _repo.order.ListAllAsync())
                .OrderByDescending(o => o.OrderDate)
                .FirstOrDefault(o => string.Equals(o.status, "pending", StringComparison.OrdinalIgnoreCase));

            var order = existingOrder ?? new Order
            {
                OrderDate = DateTime.Now,
                status = "pending"
            };

            if (existingOrder == null)
            {
                await _repo.order.AddAsync(order);
            }

            var cartItem = CartItemMapper.ToModel(quantity, product, order);
            await _repo.cartItem.AddAsync(cartItem);
            await _repo.SavechangesAsync();
        }

        public async Task UpdateCartItemAsync(int id, int quantity)
        {
            var cartItem = await _repo.cartItem.GetByPublicIdAsync(ci => ci.id == id);
            if (cartItem == null)
                throw new InvalidOperationException("Cart item not found");

            cartItem.quantity = quantity;
            _repo.cartItem.UpdateAsync(cartItem);
            await _repo.SavechangesAsync();
        }

        public async Task DeleteCartItemAsync(int id)
        {
            var cartItem = await _repo.cartItem.GetByPublicIdAsync(ci => ci.id == id);
            if (cartItem == null)
                throw new InvalidOperationException("Cart item not found");

            _repo.cartItem.DeleteAsync(cartItem);
            await _repo.SavechangesAsync();
        }
    }
}
