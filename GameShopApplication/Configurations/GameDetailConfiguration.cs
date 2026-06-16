using GameShopApplication.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace GameShopApplication.Configurations
{
    public class GameDetailConfiguration : IEntityTypeConfiguration<GameDetail>
    {
        public void Configure(EntityTypeBuilder<GameDetail> builder)
        {
            builder.Property(x => x.Overview)
            .IsRequired()
            .HasMaxLength(5000);

            builder.Property(x => x.Tutorial)
                .IsRequired()
                .HasMaxLength(5000);

            builder.Property(x => x.MinimumRequirements)
                .HasMaxLength(2000);

            builder.Property(x => x.RecommendedRequirements)
                .HasMaxLength(2000);

            builder.HasIndex(x => x.GameId)
                .IsUnique();
        }
    }
}
