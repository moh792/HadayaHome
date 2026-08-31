using DTOs;

namespace Interfaces
{
    public interface IOrderService
    {
        Task<OrderResponseDto> GetOrderByIdAsync(string id);
        Task<IEnumerable<OrderResponseDto>> ListAllOrdersAsync();
        Task CreateOrderAsync(createOrderDto itemsDto);
        Task UpdateOrderAsync(string id, updateStatus orderDto);
        Task DeleteOrderAsync(string id);
    }
}
