using FriendPeanut.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FriendPeanut.Infrastructure.Persistence.Configurations;

public sealed class ItemConfiguration : IEntityTypeConfiguration<Item>
{
    public void Configure(EntityTypeBuilder<Item> builder)
    {
        builder.ToTable("items");
        builder.HasKey(i => i.Id);
        builder.Property(i => i.Code).HasMaxLength(50).IsRequired();
        builder.Property(i => i.Name).HasMaxLength(300).IsRequired();
        builder.Property(i => i.BaseUnitCode).HasMaxLength(20).IsRequired();
        builder.HasIndex(i => i.Code).IsUnique();
        builder.Property(i => i.Version).IsConcurrencyToken();
        builder.HasQueryFilter(i => i.IsActive);
    }
}