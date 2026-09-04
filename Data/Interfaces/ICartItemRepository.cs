using HadayaModels;

namespace Interfaces
{
    public interface ICartItemRepository
    {
        Task<IEnumerable<CartItems>> ListAllAsync();
        Task<CartItems?> GetByIdAsync(int id);
        Task<IEnumerable<CartItems>> GetByOrderIdAsync(int orderId);
        Task<IEnumerable<CartItems>> GetByOrderNumberAsync(string orderNumber);
        Task<CartItems> AddAsync(CartItems cartItem);
        Task UpdateQuantityAsync(int id, int quantity);
        Task DeleteAsync(int id);
    }
}
