using Microsoft.AspNetCore.Identity;

namespace GameShopApplication.Models
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = string.Empty;
        public decimal Balance { get; set; } = 500;
        public ICollection<UserGame> UserGames { get; set; } = [];
        public ICollection<Order> Orders { get; set; } = [];
    }
}
