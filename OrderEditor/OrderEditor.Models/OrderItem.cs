using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderEditor.Models;

public class OrderItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [ForeignKey(nameof(Order))]
    public Guid OrderId { get; set; }

    [ForeignKey(nameof(Product))]
    public Guid ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(0, int.MaxValue)]
    public int UnitPriceInCents { get; set; }

    public Order Order { get; set; } = null!;

    public Product Product { get; set; } = null!;
}