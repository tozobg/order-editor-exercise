using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderEditor.Models;

namespace OrderEditor.Data.Configurations;

internal class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public static readonly Guid WirelessMouseOrderItemId =
        Guid.Parse("30000000-0000-0000-0000-000000000001");

    public static readonly Guid UsbCHubOrderItemId =
        Guid.Parse("30000000-0000-0000-0000-000000000002");

    public static readonly Guid HeadsetOrderItemId =
        Guid.Parse("30000000-0000-0000-0000-000000000003");

    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.HasIndex(x => new { x.OrderId, x.ProductId })
            .IsUnique();

        builder.HasOne(x => x.Order)
            .WithMany(x => x.Items)
            .HasForeignKey(x => x.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Product)
            .WithMany(x => x.OrderItems)
            .HasForeignKey(x => x.ProductId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasData(
            new OrderItem
            {
                Id = WirelessMouseOrderItemId,
                OrderId = OrderConfiguration.OrderId,
                ProductId = ProductConfiguration.WirelessMouseId,
                Quantity = 2,
                UnitPriceInCents = 2499
            },
            new OrderItem
            {
                Id = UsbCHubOrderItemId,
                OrderId = OrderConfiguration.OrderId,
                ProductId = ProductConfiguration.UsbCHubId,
                Quantity = 1,
                UnitPriceInCents = 3950
            },
            new OrderItem
            {
                Id = HeadsetOrderItemId,
                OrderId = OrderConfiguration.OrderId,
                ProductId = ProductConfiguration.HeadsetId,
                Quantity = 1,
                UnitPriceInCents = 6490
            });
    }
}