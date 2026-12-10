using Microsoft.AspNetCore.Mvc;
using OrderEditor.Core.Interfaces.Services;

namespace OrderEditor.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IOrderService _orderService;

    public ProductsController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        var products = await _orderService.GetProductsAsync();

        return Ok(products);
    }
}