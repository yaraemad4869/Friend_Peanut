using FriendPeanut.Domain.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FriendPeanut.Infrastructure.Persistence.Configurations;

public sealed class StockDocumentConfiguration : IEntityTypeConfiguration<StockDocument>
{
    public void Configure(EntityTypeBuilder<StockDocument> builder)
    {
        builder.ToTable("stock_documents");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Number).HasMaxLength(100).IsRequired();
        builder.Property(d => d.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(d => d.OperationType).HasConversion<string>().HasMaxLength(50);
        builder.Property(d => d.Notes).HasMaxLength(2000);
        builder.Property(d => d.Version).IsConcurrencyToken();
        builder.HasIndex(d => d.Number).IsUnique();
        builder.HasIndex(d => d.WarehouseId);
        builder.HasIndex(d => d.Status);
        builder.HasIndex(d => d.BusinessDate);
    }
}