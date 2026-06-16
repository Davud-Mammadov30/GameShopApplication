using GameShopApplication.Models.Common;

namespace GameShopApplication.Models
{
    public class Order : BaseEntity
    {
        public string AppUserId { get; set; } = string.Empty;
        public AppUser AppUser { get; set; }

        public decimal TotalPrice { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = [];
    }
}
