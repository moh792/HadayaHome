namespace DTOs
{
    public class CartItemsResponseDto
    {
        public string? orderNumber { get; set; }
        public string? ProductName { get; set; }
        public string? ProductId {get; set;}
        public double unitPrice { get; set; }
        public int Quantity { get; set; }
    }
}