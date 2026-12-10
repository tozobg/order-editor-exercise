using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrderEditor.Models;

namespace OrderEditor.Data.Configurations;

internal class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public static readonly Guid CustomerId =
        Guid.Parse("a3f2c8e1-7b4d-4a91-9c62-5e8d1f3a6b20");

    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasData(
            new Customer
            {
                Id = CustomerId,
                Name = "Alex Morgan",
                Email = "alex.morgan@example.com"
            });
    }
}