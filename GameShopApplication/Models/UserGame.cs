using GameShopApplication.Models.Common;

namespace GameShopApplication.Models
{
    public class UserGame : BaseEntity
    {
        public string AppUserId { get; set; }

        public AppUser AppUser { get; set; }


        public int GameId { get; set; }

        public Game Game { get; set; }


        public DateTime PurchasedAt { get; set; }
    }
}
