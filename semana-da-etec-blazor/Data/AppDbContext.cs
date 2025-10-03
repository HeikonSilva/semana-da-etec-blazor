using Microsoft.EntityFrameworkCore;
using SemanaDaEtecBlazor.Models;

namespace SemanaDaEtecBlazor.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Sale> Sales => Set<Sale>();
    public DbSet<SaleItem> SaleItems => Set<SaleItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Product
        modelBuilder.Entity<Product>(b =>
        {
            b.Property(p => p.Name).HasMaxLength(120).IsRequired();
            b.Property(p => p.Price).HasColumnType("decimal(18,2)");
            b.Property(p => p.IsActive).HasDefaultValue(true);
            b.HasIndex(p => p.Name); // útil para buscas
        });

        // Sale
        modelBuilder.Entity<Sale>(b =>
        {
            b.Property(s => s.DateUtc).IsRequired();
        });

        // SaleItem (chave composta e relacionamentos)
        modelBuilder.Entity<SaleItem>(b =>
        {
            b.HasKey(si => new { si.SaleId, si.ProductId });

            b.Property(si => si.UnitPriceAtSale).HasColumnType("decimal(18,2)");

            b.HasOne(si => si.Sale)
                .WithMany(s => s.Items)
                .HasForeignKey(si => si.SaleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Restrict: impede excluir produto que já foi vendido
            b.HasOne(si => si.Product)
                .WithMany(p => p.SaleItems)
                .HasForeignKey(si => si.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}