using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderEditor.Models;

namespace OrderEditor.Data.Configurations;

internal class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public static readonly Guid OrderId =
        Guid.Parse("20000000-0000-0000-0000-000000000001");

    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.HasOne(x => x.Customer)
            .WithMany(x => x.Orders)
            .HasForeignKey(x => x.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new Order
            {
                Id = OrderId,
                CustomerId = CustomerConfiguration.CustomerId,
                OrderDate = new DateTime(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc)
            });
    }
}