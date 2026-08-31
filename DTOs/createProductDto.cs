using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class createProductDto
    {
        [Required]
        public string? ProductId {get; set;}
        [Required]
        public string? Name {get; set;}
        [Required]
        public string? imgURL {get; set;}
        [Required]
        public double price {get; set;}
    }
}