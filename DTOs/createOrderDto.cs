using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class createOrderDto
    {
        [Required]
        public string? PaymentMethod {get; set;}
        [Required]
        public string? Address {get; set;}
        public List<createItemsDto> Items = new List<createItemsDto>();
    }
}