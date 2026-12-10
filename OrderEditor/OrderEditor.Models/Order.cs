using System.ComponentModel.DataAnnotations.Schema;

namespace OrderEditor.Models;

public class Order
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [ForeignKey(nameof(Customer))]
    public Guid CustomerId { get; set; }

    public DateTime OrderDate { get; set; }

    public Customer Customer { get; set; } = null!;

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}