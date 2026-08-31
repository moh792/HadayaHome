namespace DTOs
{
    public class OrderResponseDto
    {
        public string? OrderNumber { get; set; }
        public string? Status { get; set; }
        public double TotalPrice { get; set; }
        public DateTime OrderDate { get; set; }
        public string? PaymentMethod { get; set; }
        public string? PaymentId { get; set; }
    }
}