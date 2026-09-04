namespace HadayaModels
{
    public class CartItems
    {
        public int id {get; set;}
        public int? OrderId {get; set;}
        public Order? order {get; set;}
        public int ProductId {get; set;}
        public Product? product {get; set;}
        public double  unitPrice {get; set;}
        public int quantity {get; set;}
    }
}