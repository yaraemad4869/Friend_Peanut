using FriendPeanut.Domain.Catalog;
using FriendPeanut.Domain.Inventory;
using FriendPeanut.Domain.Manufacturing;
using FriendPeanut.Domain.Agriculture;
using Microsoft.EntityFrameworkCore;
namespace FriendPeanut.Infrastructure.Persistence;
public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
    public DbSet<Warehouse> Warehouses => Set<Warehouse>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<StockBalance> StockBalances => Set<StockBalance>();
    public DbSet<ProductionOrder> ProductionOrders => Set<ProductionOrder>();
    public DbSet<Season> Seasons => Set<Season>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}