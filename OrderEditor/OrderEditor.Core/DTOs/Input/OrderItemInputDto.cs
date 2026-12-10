using System.ComponentModel.DataAnnotations;

namespace OrderEditor.Core.DTOs.Input;

public class OrderItemInputDto
{
    [Required(ErrorMessage = "Product ID is required.")]
    public Guid ProductId { get; set; }

    [Range(1, int.MaxValue,
        ErrorMessage = "Quantity must be a positive whole number.")]
    public int Quantity { get; set; }
}