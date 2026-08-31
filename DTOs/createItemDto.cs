using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class createItemsDto
    {
        [Required]
        public string? ProductId {get; set;}
        [Required]
        public int Quantity { get; set; }
    }
}