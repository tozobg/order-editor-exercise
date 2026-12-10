namespace OrderEditor.Core.DTOs.Output;

public class ProductDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int PriceInCents { get; set; }
}