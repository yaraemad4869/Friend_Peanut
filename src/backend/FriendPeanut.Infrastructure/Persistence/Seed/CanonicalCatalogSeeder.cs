using FriendPeanut.Domain.Catalog;
using Microsoft.EntityFrameworkCore;
namespace FriendPeanut.Infrastructure.Persistence.Seed;
public static class CanonicalCatalogSeeder
{
    public static async Task SeedAsync(DbContext dbContext, CancellationToken ct)
    {
        if (await dbContext.Set<Warehouse>().AnyAsync(ct)) return;
        var warehouses = new[]
        {
            new Warehouse(Guid.Parse("11111111-1111-1111-1111-111111111111"), "RM", "مخزن الخام"),
            new Warehouse(Guid.Parse("22222222-2222-2222-2222-222222222222"), "MZ", "مخزن المفروز"),
            new Warehouse(Guid.Parse("33333333-3333-3333-3333-333333333333"), "MK", "مخزن المفروك"),
            new Warehouse(Guid.Parse("44444444-4444-4444-4444-444444444444"), "DS", "مخزن الدش"),
            new Warehouse(Guid.Parse("55555555-5555-5555-5555-555555555555"), "AW", "مخزن العوينات"),
            new Warehouse(Guid.Parse("66666666-6666-6666-6666-666666666666"), "PK", "مخزن مواد التعبئة")
        };
        dbContext.Set<Warehouse>().AddRange(warehouses);
        await dbContext.SaveChangesAsync(ct);
    }
}