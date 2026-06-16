using GameShopApplication.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameShopApplication.Configurations
{
    public class GameConfiguration : IEntityTypeConfiguration<Game>
    {
        public void Configure(EntityTypeBuilder<Game> builder)
        {
            builder.Property(x=> x.Name).IsRequired().HasMaxLength(100);
            builder.Property(x=> x.Price).HasColumnType("decimal(18,2)").IsRequired();
            builder.Property(x=> x.ImagePath).IsRequired().HasMaxLength(1024);
            builder.Property(x => x.ReleaseDate).IsRequired();
            builder.Property(x=> x.GenreId).IsRequired();
            builder.Property(x=> x.PublisherId).IsRequired();

            builder.HasOne(x => x.Genre)
            .WithMany(x => x.Games)
            .HasForeignKey(x => x.GenreId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Publisher)
                .WithMany(x => x.Games)
                .HasForeignKey(x => x.PublisherId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.GameDetail)
                .WithOne(x => x.Game)
                .HasForeignKey<GameDetail>(x => x.GameId);
        }
    }
}
