using Microsoft.EntityFrameworkCore;
using OrderService.Domain.Entities;

namespace OrderService.Infrastructure.Context
{
    public sealed class OrderDbContext : DbContext
    {
        public OrderDbContext(DbContextOptions<OrderDbContext> options)
            : base(options)
        {
        }

        public DbSet<Order> Orders => Set<Order>();
        public DbSet<OrderItem> OrderItems => Set<OrderItem>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var order = modelBuilder.Entity<Order>();
            order.HasKey(x => x.Id);
            order.Property(x => x.BuyerId).HasMaxLength(100).IsRequired();
            order.Property(x => x.CouponCode).HasMaxLength(100);
            order.Property(x => x.DiscountRate).HasPrecision(5, 4);

            order.OwnsOne(x => x.ShippingAddress, address =>
            {
                address.Property(x => x.Line1).HasMaxLength(200).IsRequired();
                address.Property(x => x.Line2).HasMaxLength(200);
                address.Property(x => x.City).HasMaxLength(100).IsRequired();
                address.Property(x => x.State).HasMaxLength(100).IsRequired();
                address.Property(x => x.PostalCode).HasMaxLength(20).IsRequired();
                address.Property(x => x.Country).HasMaxLength(100).IsRequired();
            });

            order.HasMany(x => x.OrderItems)
                .WithOne()
                .HasForeignKey("OrderId")
                .OnDelete(DeleteBehavior.Cascade);

            var orderItem = modelBuilder.Entity<OrderItem>();
            orderItem.HasKey("OrderId", nameof(OrderItem.ProductId));
            orderItem.Property(x => x.ProductName).HasMaxLength(200).IsRequired();
            orderItem.Property(x => x.ProductUnitPrice).HasPrecision(18, 2);
            orderItem.Property(x => x.Quantity).IsRequired();

            base.OnModelCreating(modelBuilder);
        }
    }
}
