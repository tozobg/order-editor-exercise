using Microsoft.AspNetCore.Mvc;
using OrderEditor.Core.DTOs.Input;
using OrderEditor.Core.Interfaces.Services;

namespace OrderEditor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetOrder(Guid id)
    {
        var order = await _orderService.GetOrderAsync(id);

        return Ok(order);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateOrder(
        Guid id,
        [FromBody] SaveOrderDto dto)
    {
        var order = await _orderService.UpdateOrderAsync(id, dto);

        return Ok(order);
    }
}