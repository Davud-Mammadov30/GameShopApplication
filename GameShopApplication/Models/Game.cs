using GameShopApplication.Models.Common;

namespace GameShopApplication.Models
{
    public class Game : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }

        public int GenreId { get; set; }
        public Genre Genre { get; set; }

        public int PublisherId { get; set; }
        public Publisher Publisher { get; set; }

        public GameDetail GameDetail { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = [];
        public ICollection<UserGame> UserGames { get; set; } = [];
    }
}
