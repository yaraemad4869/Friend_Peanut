using FriendPeanut.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FriendPeanut.Infrastructure.Persistence.Configurations;

public sealed class FactoryConfiguration : IEntityTypeConfiguration<Factory>
{
    public void Configure(EntityTypeBuilder<Factory> builder)
    {
        builder.ToTable("factories");
        builder.HasKey(f => f.Id);
        builder.Property(f => f.Code).HasMaxLength(20).IsRequired();
        builder.Property(f => f.Name).HasMaxLength(200).IsRequired();
        builder.Property(f => f.DifferenceKind).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(f => f.Code).IsUnique();
        builder.Property(f => f.Version).IsConcurrencyToken();
        builder.HasQueryFilter(f => f.IsActive);
    }
}