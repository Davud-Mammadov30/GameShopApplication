using System.ComponentModel.DataAnnotations;

namespace GameShopApplication.ViewModels.PublisherViewModels
{
    public class PublisherCreateVM
    {
        [Required, MaxLength(100)]
        public string Name { get; set; } = string.Empty;
    }
}
