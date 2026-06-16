using GameShopApplication.Models.Common;

namespace GameShopApplication.Models
{
    public class Publisher : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public ICollection<Game> Games { get; set; } = [];
    }
}
