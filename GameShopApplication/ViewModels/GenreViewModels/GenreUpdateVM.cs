using System.ComponentModel.DataAnnotations;

namespace GameShopApplication.ViewModels.GenreViewModels
{
    public class GenreUpdateVM
    {
        public int Id { get; set; }
        [Required, MaxLength(50), MinLength(2)]
        public string Name { get; set; } = string.Empty;
    }
}
