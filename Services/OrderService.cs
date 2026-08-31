using DTOs;
using Interfaces;
using HadayaMapper;
namespace Services
{
    public class OrderService : IOrderService
    {
        private readonly IWorkFlow _repo;

        public OrderService(IWorkFlow repo)
        {
            _repo = repo;
        }

        public async Task<OrderResponseDto> GetOrderByIdAsync(string id)
        {
            var order = await _repo.order.GetByPublicIdAsync(o => o.orderNumber == id);
            if (order == null)
                throw new InvalidOperationException("Order not found");
                else
                    return OrderMapper.ToDTO(order);
        }

        public async Task<IEnumerable<OrderResponseDto>> ListAllOrdersAsync()
        {
            var orders = await _repo.order.ListAllAsync();
            return orders.Select(OrderMapper.ToDTO);
        }
        public async Task CreateOrderAsync(createOrderDto itemsDto/*, string userId*/)
        {
            
        }
        public async Task UpdateOrderAsync(string id, updateStatus orderDto)
        {
            var order = await _repo.order.GetByPublicIdAsync(o => o.orderNumber == id);
            if (order == null  )
                throw new InvalidOperationException("Order not found");
            if(!string.IsNullOrEmpty(orderDto.status) && order != null)
            {
                OrderMapper.updateStatus(order, orderDto.status);
                await _repo.SavechangesAsync();
            }
        }
        public async Task DeleteOrderAsync(string id)
        {
            var order = await _repo.order.GetByPublicIdAsync(o => o.orderNumber == id);
            if (order == null)
                throw new InvalidOperationException("Order not found");
            _repo.order.DeleteAsync(order);
            await _repo.SavechangesAsync();
        }
    }
}