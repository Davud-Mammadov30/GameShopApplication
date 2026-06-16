using System.ComponentModel.DataAnnotations;

namespace GameShopApplication.ViewModels.PublisherViewModels
{
    public class PublisherUpdateVM
    {
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
