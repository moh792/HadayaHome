namespace HadayaModels
{
    public class Order
    {
        public int  id {get; set;}
        public string orderNumber {get; private set;}
        public string status = "pending";
        public string? Address {get; set;}
        public double TotalPrice {get; private set;}
        public DateTime OrderDate{get; set;}
        public string? customerId {get; set;}
        public Customer? customer {get; set;}
        public string? paymentMethod {get; set;}
        public string? PaymentId {get; set;}
        public ICollection<CartItems> cartItems = new List<CartItems>();
        public Order()
        {
            orderNumber = "OR-" + Guid.NewGuid().ToString("N")[..8].ToUpper();
        }
    }
}