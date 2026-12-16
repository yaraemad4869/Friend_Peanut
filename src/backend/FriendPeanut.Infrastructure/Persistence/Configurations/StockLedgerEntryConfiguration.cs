using FriendPeanut.Domain.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FriendPeanut.Infrastructure.Persistence.Configurations;

public sealed class StockLedgerEntryConfiguration : IEntityTypeConfiguration<StockLedgerEntry>
{
    public void Configure(EntityTypeBuilder<StockLedgerEntry> builder)
    {
        builder.ToTable("stock_ledger_entries");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.QuantityDelta).HasColumnType("numeric(18,3)").IsRequired();
        builder.Property(e => e.UnitCode).HasMaxLength(20).IsRequired();
        builder.HasIndex(e => e.PostingBatchId);
        builder.HasIndex(e => new { e.WarehouseId, e.ItemId, e.LotId });
        builder.HasIndex(e => e.OccurredAtUtc);
    }
}