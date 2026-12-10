namespace OrderEditor.Core.DTOs.Output;

public class OrderDto
{
    public Guid Id { get; set; }
    public DateTime OrderDate { get; set; }
    public CustomerDto Customer { get; set; } = null!;
    public List<OrderItemDto> Items { get; set; } = new();
    public int TotalInCents { get; set; }
}