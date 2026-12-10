using OrderEditor.Core.DTOs.Input;
using OrderEditor.Core.DTOs.Output;

namespace OrderEditor.Core.Interfaces.Services;

public interface IOrderService
{
    Task<OrderDto> GetOrderAsync(Guid id);
    Task<IEnumerable<ProductDto>> GetProductsAsync();

    Task<OrderDto> UpdateOrderAsync(Guid id, SaveOrderDto dto);
}