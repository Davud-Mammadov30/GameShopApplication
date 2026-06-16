using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GameShopApplication.ViewModels.GameViewModels
{
    public class GameCreateVM
    {
        [Required, MaxLength(100), MinLength(2)]
        public string Name { get; set; } = string.Empty;
        [Required]
        [Precision(18, 2)]
        [Range(0, double.MaxValue)]
        public decimal Price { get; set; }
        [Required]
        public IFormFile Image { get; set; } = null!;
        [Required]
        public DateTime ReleaseDate { get; set; }
        [Required]
        public int GenreId { get; set; }
        [Required]
        public int PublisherId { get; set; }
    }
}
