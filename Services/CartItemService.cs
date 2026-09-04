using DTOs;
using HadayaMapper;
using Interfaces;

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
            var cartItem = await _repo.CartItem.GetByIdAsync(id);
            if (cartItem == null)
                throw new InvalidOperationException("Cart item not found");

            return CartItemMapper.ToDto(cartItem);
        }

        public async Task<IEnumerable<CartItemsResponseDto>> ListCartItemsByOrderAsync(string orderNumber)
        {
            var order = await _repo.order.GetByOrderNumberAsync(orderNumber);
            if (order == null)
                throw new InvalidOperationException("Order not found");

            var cartItems = await _repo.CartItem.GetByOrderNumberAsync(orderNumber);
            return cartItems.Select(CartItemMapper.ToDto);
        }

        public async Task<IEnumerable<CartItemsResponseDto>> ListAllCartItemsAsync()
        {
            var cartItems = await _repo.CartItem.ListAllAsync();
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

            var cartItem = CartItemMapper.ToModel(quantity, product);
            await _repo.CartItem.AddAsync(cartItem);
            await _repo.SavechangesAsync();
        }

        public async Task UpdateCartItemAsync(int id, int quantity)
        {
            if (quantity <= 0)
                throw new InvalidOperationException("Quantity must be greater than zero");

            await _repo.CartItem.UpdateQuantityAsync(id, quantity);
            await _repo.SavechangesAsync();
        }

        public async Task DeleteCartItemAsync(int id)
        {
            // var cartItem = await _repo.CartItem.GetByIdAsync(id);
            // if (cartItem == null)
            //     throw new InvalidOperationException("Cart item not found");

            await _repo.CartItem.DeleteAsync(id);
            await _repo.SavechangesAsync();
        }
    }
}
