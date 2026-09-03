using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string? Email { get; set; }
        
        [Required]
        public string? Name { get; set; }
        
        [Required]
        [Phone]
        public string? PhoneNumber { get; set; }
        
        [Required]
        [MinLength(6)]
        public string? Password { get; set; }
        
        [Required]
        [Compare("Password")]
        public string? ConfirmPassword { get; set; }
        public string? roleName { get; set; }
    }
}
