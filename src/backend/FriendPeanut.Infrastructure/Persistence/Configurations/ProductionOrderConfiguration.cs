using FriendPeanut.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FriendPeanut.Infrastructure.Persistence.Configurations;

public sealed class ProductionOrderConfiguration : IEntityTypeConfiguration<ProductionOrder>
{
    public void Configure(EntityTypeBuilder<ProductionOrder> builder)
    {
        builder.ToTable("production_orders");
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Number).HasMaxLength(100).IsRequired();
        builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(o => o.TotalInputMass).HasColumnType("numeric(18,3)");
        builder.Property(o => o.TotalOutputMass).HasColumnType("numeric(18,3)");
        builder.Property(o => o.DifferenceMass).HasColumnType("numeric(18,3)");
        builder.Property(o => o.Version).IsConcurrencyToken();
        builder.HasIndex(o => o.Number).IsUnique();
        builder.HasIndex(o => o.FactoryId);
        builder.HasIndex(o => o.Status);
    }
}