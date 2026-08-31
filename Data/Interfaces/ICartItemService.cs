using DTOs;

namespace Interfaces
{
    public interface ICartItemService
    {
        Task<CartItemsResponseDto> GetCartItemByIdAsync(int id);
        Task<IEnumerable<CartItemsResponseDto>> ListCartItemsByOrderAsync(string orderNumber);
        Task<IEnumerable<CartItemsResponseDto>> ListAllCartItemsAsync();
        Task CreateCartItemAsync(string productId, int quantity);
        Task UpdateCartItemAsync(int id, int quantity);
        Task DeleteCartItemAsync(int id);
    }
}
