using InventoryService.Models;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Data
{
    public class InventoryDbContext : DbContext
    {
        public InventoryDbContext(DbContextOptions<InventoryDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<StockReservation> StockReservations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Product configuration
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.Property(p => p.Name)
                      .IsRequired()
                      .HasMaxLength(200);

                entity.Property(p => p.Price)
                      .HasPrecision(18, 2); // currency precision

                entity.Property(p => p.AvailableStock)
                      .IsRequired();

                entity.Property(p => p.ReservedStock)
                      .IsRequired();
            });

            // StockReservation configuration
            modelBuilder.Entity<StockReservation>(entity =>
            {
                entity.HasKey(sr => sr.Id);

                entity.Property(sr => sr.ReservedAt)
                      .IsRequired();
            });
        }
    }
}
