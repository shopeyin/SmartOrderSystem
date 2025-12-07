using Microsoft.EntityFrameworkCore;
using PaymentService.Models;


namespace PaymentService.Data
{
    public class PaymentDbContext : DbContext
    {
        public PaymentDbContext(DbContextOptions<PaymentDbContext> options)
            : base(options)
        {
        }

        public DbSet<Payment> Payments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            var payment = modelBuilder.Entity<Payment>();

            payment.HasKey(p => p.Id);

            payment.Property(p => p.Amount)
                   .HasPrecision(18, 2);

            payment.Property(p => p.Status)
                   .IsRequired();

            payment.Property(p => p.CreatedAt)
                   .IsRequired();

            payment.Property(p => p.UpdatedAt)
                   .IsRequired();
        }
    }
}


