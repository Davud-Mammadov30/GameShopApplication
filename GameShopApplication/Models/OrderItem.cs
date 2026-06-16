using GameShopApplication.Models.Common;

namespace GameShopApplication.Models
{
    public class OrderItem : BaseEntity
    {
        public int GameId { get; set; }
        public Game Game { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }

        public decimal Price { get; set; }
    }
}
