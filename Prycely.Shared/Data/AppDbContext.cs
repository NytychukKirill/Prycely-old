using Microsoft.EntityFrameworkCore;
using Prycely.Shared.Models;

namespace Prycely.Shared.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<City> Cities { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductBarcode> Barcodes { get; set; }
        public DbSet<PriceRecord> Prices { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProductBarcode>()
                .HasIndex(b => b.Code)
                .IsUnique();

            modelBuilder.Entity<PriceRecord>()
                .Property(p => p.CurrentPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PriceRecord>()
                .Property(p => p.OldPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .HasMany(p => p.Barcodes)
                .WithOne(b => b.Product)
                .HasForeignKey(b => b.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Product>()
                .HasMany(p => p.Prices)
                .WithOne(pr => pr.Product)
                .HasForeignKey(pr => pr.ProductId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
