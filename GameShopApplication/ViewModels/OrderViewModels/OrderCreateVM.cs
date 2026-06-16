using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace GameShopApplication.ViewModels.OrderViewModels
{
    public class OrderCreateVM
    {
        [Required]
        public string AppUserId { get; set; } = string.Empty;
        [Required]
        [Precision(18, 2)]
        [Range(0, double.MaxValue)]
        public decimal TotalPrice { get; set; }
    }
}
