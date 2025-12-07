using Microsoft.EntityFrameworkCore;
using OrderService.Models;

namespace OrderService.Data
{
    public static class OrderDbContextModelBuilder
    {
        public static void Configure(ModelBuilder modelBuilder)
        {
            var order = modelBuilder.Entity<Order>();

            order.HasKey(o => o.Id);

            // decimal configuration
            order.Property(o => o.TotalAmount)
                 .HasPrecision(18, 2);

            order.OwnsMany(o => o.Items, items =>
            {
                items.WithOwner().HasForeignKey("OrderId");

                items.HasKey(i => i.Id); // now this is a real key

                items.Property(i => i.Id)
                     .ValueGeneratedNever(); // IDs come from client or service

                items.Property(i => i.UnitPrice).HasPrecision(18, 2);
            });
        }
    }

}
