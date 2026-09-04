using DTOs;
using HadayaModels;

namespace HadayaMapper
{
    public static class OrderMapper
    {
        public static OrderResponseDto ToDTO(Order model)
        {
            return new OrderResponseDto
            {
                OrderNumber= model.orderNumber,
                Status= model.status,
                TotalPrice = model.TotalPrice,
                OrderDate = model.OrderDate,
                PaymentMethod = model.paymentMethod,
                PaymentId = model.PaymentId
            };
        }

        public static Order ToModel(createOrderDto dto)
        {
            return new Order
            {
                Address = dto.Address,
                paymentMethod = dto.PaymentMethod,
            };
        }

        public static void updateStatus(Order model, string status)
        {
            model.status = status;
        }
    }
}