using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class UpdateProductDto
    {
        public double Price {get ; set;}
        public string? imgURL {get ; set;}
    }
}