using DTOs;
using HadayaMapper;
using Interfaces;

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
            var order = await _repo.order.GetByOrderNumberAsync(id);
            if (order == null)
                throw new InvalidOperationException("Order not found");

            return OrderMapper.ToDTO(order);
        }

        public async Task<IEnumerable<OrderResponseDto>> ListAllOrdersAsync()
        {
            var orders = await _repo.order.ListAllAsync();
            return orders.Select(OrderMapper.ToDTO);
        }

        public async Task CreateOrderAsync(createOrderDto itemsDto)
        {
            var order = OrderMapper.ToModel(itemsDto);
            await _repo.order.AddAsync(order);
            await _repo.SavechangesAsync();
        }

        public async Task UpdateOrderAsync(string id, updateStatus orderDto)
        {
            var order = await _repo.order.GetByOrderNumberAsync(id);
            if (order == null)
                throw new InvalidOperationException("Order not found");

            if (!string.IsNullOrWhiteSpace(orderDto.status))
            {
                OrderMapper.updateStatus(order, orderDto.status);
                await _repo.SavechangesAsync();
            }
        }

        public async Task DeleteOrderAsync(string id)
        {
            var order = await _repo.order.GetByOrderNumberAsync(id);
            if (order == null)
                throw new InvalidOperationException("Order not found");

            await _repo.order.DeleteAsync(order);
            await _repo.SavechangesAsync();
        }
    }
}