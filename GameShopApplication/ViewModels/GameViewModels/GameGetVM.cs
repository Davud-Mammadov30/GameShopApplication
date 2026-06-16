namespace GameShopApplication.ViewModels.GameViewModels
{
    public class GameGetVM
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string ImagePath { get; set; } = string.Empty;
        public DateTime ReleaseDate { get; set; }
        public int GenreId { get; set; }
        public int PublisherId { get; set; }
        public string PublisherName { get; set; } = string.Empty;
        public string GenreName { get; set; } = string.Empty;
    }
}
