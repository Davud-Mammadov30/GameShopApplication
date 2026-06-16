namespace GameShopApplication.ViewModels.GameDetailViewModels
{
    public class GameDetailGetVM
    {
        public int Id { get; set; }
        public string Overview { get; set; } = string.Empty;
        public string Tutorial { get; set; } = string.Empty;

        public string MinimumRequirements { get; set; } = string.Empty;
        public string RecommendedRequirements { get; set; } = string.Empty;

        public int GameId { get; set; }
        public string GameName { get; set; } = string.Empty;
    }
}
