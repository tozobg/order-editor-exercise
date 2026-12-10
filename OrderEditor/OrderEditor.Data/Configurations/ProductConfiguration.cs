using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderEditor.Models;

namespace OrderEditor.Data.Configurations;

internal class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public static readonly Guid WirelessMouseId =
        Guid.Parse("10000000-0000-0000-0000-000000000001");

    public static readonly Guid MechanicalKeyboardId =
        Guid.Parse("10000000-0000-0000-0000-000000000002");

    public static readonly Guid UsbCHubId =
        Guid.Parse("10000000-0000-0000-0000-000000000003");

    public static readonly Guid MonitorStandId =
        Guid.Parse("10000000-0000-0000-0000-000000000004");

    public static readonly Guid WebcamId =
        Guid.Parse("10000000-0000-0000-0000-000000000005");

    public static readonly Guid HeadsetId =
        Guid.Parse("10000000-0000-0000-0000-000000000006");

    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.HasData(
            new Product
            {
                Id = WirelessMouseId,
                Name = "Wireless Mouse",
                PriceInCents = 2499
            },
            new Product
            {
                Id = MechanicalKeyboardId,
                Name = "Mechanical Keyboard",
                PriceInCents = 7999
            },
            new Product
            {
                Id = UsbCHubId,
                Name = "USB-C Hub",
                PriceInCents = 3950
            },
            new Product
            {
                Id = MonitorStandId,
                Name = "Monitor Stand",
                PriceInCents = 3200
            },
            new Product
            {
                Id = WebcamId,
                Name = "Webcam",
                PriceInCents = 5499
            },
            new Product
            {
                Id = HeadsetId,
                Name = "Headset",
                PriceInCents = 6490
            });
    }
}