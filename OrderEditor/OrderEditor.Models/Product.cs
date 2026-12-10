using System.ComponentModel.DataAnnotations;

namespace OrderEditor.Models;

public class Product
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int PriceInCents { get; set; }

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}