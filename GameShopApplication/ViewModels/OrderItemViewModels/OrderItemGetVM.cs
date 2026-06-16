namespace GameShopApplication.ViewModels.OrderItemViewModels
{
    public class OrderItemGetVM
    {
        public int Id { get; set; }
        public int GameId { get; set; }
        public int OrderId { get; set; }
        public decimal Price { get; set; }
    }
}
