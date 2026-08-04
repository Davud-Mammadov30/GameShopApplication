namespace GameShopApplication.Models.Common
{
    public abstract class BaseEntity
    {
        public int Id { get; set; } //Not repeating the Id property in each entity class, we can avoid code duplication and ensure consistency across all entities. This makes it easier to manage and maintain the codebase, as any changes to the Id property can be made in one place (the BaseEntity class) rather than in multiple entity classes.
    }
}
