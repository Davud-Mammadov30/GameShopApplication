using GameShopApplication.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameShopApplication.Configurations
{
    public class UserGameConfiguration : IEntityTypeConfiguration<UserGame>
    {
        public void Configure(EntityTypeBuilder<UserGame> builder)
        {
            builder.HasKey(x => x.Id);


            builder.HasOne(x => x.AppUser)
                .WithMany(x => x.UserGames)
                .HasForeignKey(x => x.AppUserId);


            builder.HasOne(x => x.Game)
                .WithMany(x => x.UserGames)
                .HasForeignKey(x => x.GameId);


            builder.HasIndex(x => new
            {
                x.AppUserId,
                x.GameId

            }).IsUnique();
        }
    }
}
