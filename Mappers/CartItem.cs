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

        public static CartItems ToModel( int quant  ,Product productt )
        {
            return new CartItems
            {
                // product = productt,
                unitPrice = productt.price,
                ProductId = productt.id,
                quantity = quant
            };
        }
    }
}