using Microsoft.AspNetCore.Identity;
namespace HadayaModels
{
    public class Customer :IdentityUser
    {
        public string? Name { get; set; }
        public string? phoneNumber {get; set;}
        public ICollection<Order> orders { get; set;} = new List<Order>();
    }
}