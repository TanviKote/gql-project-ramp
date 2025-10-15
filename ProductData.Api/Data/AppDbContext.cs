using Microsoft.EntityFrameworkCore;
using ProductData.Api.Models;

namespace ProductData.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // Table mapping for Product
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Fluent configuration (optional overrides)
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");

            entity.Property(p => p.Name)
                  .IsRequired()
                  .HasMaxLength(100);

            entity.Property(p => p.Category)
                  .IsRequired()
                  .HasMaxLength(50);

            entity.Property(p => p.Price)
                  .HasPrecision(10, 2);

            entity.Property(p => p.CreatedAt)
                  .HasDefaultValueSql("CURRENT_TIMESTAMP");
        });
    }
}
