using System.ComponentModel.DataAnnotations;

namespace OrderEditor.Core.DTOs.Input;

public class SaveOrderDto
{
    [Required(ErrorMessage = "Order must contain at least one item.")]
    [MinLength(1, ErrorMessage = "Order must contain at least one item.")]
    public List<OrderItemInputDto> Items { get; set; } = new();
}