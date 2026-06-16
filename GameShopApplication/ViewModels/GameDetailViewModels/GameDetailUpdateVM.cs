using System.ComponentModel.DataAnnotations;

namespace GameShopApplication.ViewModels.GameDetailViewModels
{
    public class GameDetailUpdateVM
    {
        public int Id { get; set; }
        [Required, MaxLength(5000)]
        public string Overview { get; set; } = string.Empty;
        [Required, MaxLength(5000)]
        public string Tutorial { get; set; } = string.Empty;
        [Required, MaxLength(2000)]
        public string MinimumRequirements { get; set; } = string.Empty;
        [Required, MaxLength(2000)]
        public string RecommendedRequirements { get; set; } = string.Empty;
        [Required]
        public int GameId { get; set; }
    }
}
