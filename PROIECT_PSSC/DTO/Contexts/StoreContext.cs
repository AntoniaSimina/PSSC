using Microsoft.EntityFrameworkCore;
using DTO.models;
namespace DTO.contexts;

public class StoreContext : DbContext
{
    public StoreContext(DbContextOptions<StoreContext> options) : base(options) {}

    public DbSet<Product>? Products { get; set; }
    public DbSet<OrderHeader>? OrderHeaders { get; set; }
    public DbSet<OrderLine>? OrderLines { get; set; }
    public DbSet<Receipt>? Receipts { get; set; }
    public DbSet<AWB>? AWBs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OrderHeader>()
            .HasKey(oh => oh.OrderId);

        modelBuilder.Entity<OrderHeader>()
            .HasMany(oh => oh.OrderLines)
            .WithOne(ol => ol.OrderHeader)
            .HasForeignKey(ol => ol.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderLine>()
            .HasOne(ol => ol.Product)
            .WithMany()
            .HasForeignKey(ol => ol.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Receipt>()
            .HasOne(r => r.OrderHeader)
            .WithMany()
            .HasForeignKey(r => r.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

         modelBuilder.Entity<AWB>()
            .HasOne(a => a.OrderHeader)
            .WithMany()
            .HasForeignKey(a => a.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}