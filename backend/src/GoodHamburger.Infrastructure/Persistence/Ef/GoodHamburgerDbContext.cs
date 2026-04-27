using GoodHamburger.Infrastructure.Persistence.Ef.Models;
using Microsoft.EntityFrameworkCore;

namespace GoodHamburger.Infrastructure.Persistence.Ef;

public sealed class GoodHamburgerDbContext : DbContext
{
    public GoodHamburgerDbContext(DbContextOptions<GoodHamburgerDbContext> options) : base(options) { }

    public DbSet<MenuItemRow> MenuItems => Set<MenuItemRow>();
    public DbSet<OrderRow> Orders => Set<OrderRow>();
    public DbSet<OrderItemRow> OrderItems => Set<OrderItemRow>();
    public DbSet<DiscountRuleRow> DiscountRules => Set<DiscountRuleRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MenuItemRow>(b =>
        {
            b.ToTable("MenuItems");
            b.HasKey(x => x.Code);
            b.Property(x => x.Code).HasMaxLength(50);
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.Property(x => x.Type).IsRequired();
            b.Property(x => x.Price).HasPrecision(10, 2);
        });

        modelBuilder.Entity<OrderRow>(b =>
        {
            b.ToTable("Orders");
            b.HasKey(x => x.Id);
            b.Property(x => x.CreatedAt).IsRequired();
            b.Property(x => x.UpdatedAt).IsRequired();
            b.HasMany(x => x.Items)
                .WithOne()
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItemRow>(b =>
        {
            b.ToTable("OrderItems");
            b.HasKey(x => x.Id);
            b.Property(x => x.Code).HasMaxLength(50).IsRequired();
            b.Property(x => x.Name).HasMaxLength(200).IsRequired();
            b.Property(x => x.Type).IsRequired();
            b.Property(x => x.Price).HasPrecision(10, 2);
            b.HasIndex(x => new { x.OrderId, x.Code }).IsUnique(false);
        });

        modelBuilder.Entity<DiscountRuleRow>(b =>
        {
            b.ToTable("DiscountRules");
            b.HasKey(x => x.Id);
            b.Property(x => x.Percentage).HasPrecision(5, 4);
        });
    }
}

