namespace OrderEditor.Core.DTOs.Output;

public class OrderItemDto
{
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int UnitPriceInCents { get; set; }
    public int LineTotalInCents { get; set; }
}