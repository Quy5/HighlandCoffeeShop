using Microsoft.AspNetCore.Identity;

namespace HighlandCoffeeShop.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
    }
}
