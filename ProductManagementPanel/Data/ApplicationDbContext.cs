using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProductManagementPanel.Models;

namespace ProductManagementPanel.Data;

/// <summary>
/// EF Core context. Inherits IdentityDbContext so the Identity schema
/// (users, roles, claims) lives in the same database and migration set.
/// A global query filter enforces soft-delete transparently across the app.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<StockMovement> StockMovements => Set<StockMovement>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Product>(entity =>
        {
            // SQLite has no native decimal type. Storing Price as REAL (double)
            // lets ORDER BY / SUM work correctly at the SQL level. Precision is
            // ample for product prices. (On SQL Server you'd use decimal(18,2).)
            entity.Property(p => p.Price).HasConversion<double>();
            entity.HasIndex(p => p.Category);
            entity.HasIndex(p => p.Name);

            // Soft-delete: every LINQ query silently excludes deleted rows.
            entity.HasQueryFilter(p => !p.IsDeleted);

            // Optional supplier — keep the product if its supplier goes away.
            entity.HasOne(p => p.Supplier)
                  .WithMany()
                  .HasForeignKey(p => p.SupplierId)
                  .OnDelete(DeleteBehavior.SetNull);
        });

        builder.Entity<AuditLog>(entity =>
        {
            entity.HasIndex(a => a.Timestamp);
            entity.HasIndex(a => a.ActionType);
        });

        builder.Entity<Category>(entity =>
        {
            entity.HasIndex(c => c.Name);
            entity.HasQueryFilter(c => !c.IsDeleted);
        });

        builder.Entity<StockMovement>(entity =>
        {
            entity.HasIndex(m => m.ProductId);
            entity.HasIndex(m => m.CreatedAt);
            entity.HasOne(m => m.Product)
                  .WithMany()
                  .HasForeignKey(m => m.ProductId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Supplier>(entity =>
        {
            entity.HasIndex(s => s.Name);
            entity.HasQueryFilter(s => !s.IsDeleted);
        });
    }
}
