namespace GameShopApplication.ViewModels.OrderViewModels
{
    public class OrderGetVM
    {
        public int Id { get; set; }
        public string AppUserId { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
    }
}
