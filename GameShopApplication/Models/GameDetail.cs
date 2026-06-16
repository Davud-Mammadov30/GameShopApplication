using GameShopApplication.Models.Common;

namespace GameShopApplication.Models
{
    public class GameDetail : BaseEntity
    {
        public string Overview { get; set; } = string.Empty;
        public string Tutorial { get; set; } = string.Empty;

        public string MinimumRequirements { get; set; } = string.Empty;
        public string RecommendedRequirements { get; set; } = string.Empty;

        public int GameId { get; set; }
        public Game Game { get; set; }
    }
}
