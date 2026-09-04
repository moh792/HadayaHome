using HadayaModels;

namespace Interfaces
{
    public interface IOrderRepository
    {
        Task<Order?> GetByOrderNumberAsync(string orderNumber);
        Task<IEnumerable<Order>> ListAllAsync();
        Task<Order> AddAsync(Order order);
        Task DeleteAsync(Order order);
    }
}
