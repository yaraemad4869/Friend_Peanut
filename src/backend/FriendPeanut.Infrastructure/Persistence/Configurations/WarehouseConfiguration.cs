using FriendPeanut.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace FriendPeanut.Infrastructure.Persistence.Configurations;
public sealed class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.ToTable("warehouses");
        builder.HasKey(w => w.Id);
        builder.Property(w => w.Code).HasMaxLength(20).IsRequired();
        builder.Property(w => w.Name).HasMaxLength(200).IsRequired();
        builder.HasIndex(w => w.Code).IsUnique();
        builder.Property(w => w.Version).IsConcurrencyToken();
        builder.HasQueryFilter(w => w.IsActive);
    }
}