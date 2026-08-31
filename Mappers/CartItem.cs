using DTOs;
using HadayaModels;

namespace HadayaMapper
{
    public static class CartItemMapper
    {
        public static CartItemsResponseDto ToDto(CartItems model)
        {
            return new CartItemsResponseDto
            {
                orderNumber = model.order?.orderNumber,
                ProductName = model.product?.Name,
                ProductId = model.product?.ProductId,
                unitPrice = model.product?.price?? 0,
                Quantity = model.quantity
            };
        }

        public static CartItems ToModel( int quant  ,Product product , Order orderr)
        {
            return new CartItems
            {
                product = product,
                order = orderr,
                OrderId = orderr.id,
                unitPrice = product.price,
                ProductId = product.id,
                quantity = quant
            };
        }
    }
}