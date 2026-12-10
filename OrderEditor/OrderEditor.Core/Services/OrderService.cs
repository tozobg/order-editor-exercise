using OrderEditor.Core.DTOs.Input;
using OrderEditor.Core.DTOs.Output;
using OrderEditor.Core.Exceptions;
using OrderEditor.Core.Interfaces;
using OrderEditor.Core.Interfaces.Services;
using OrderEditor.Core.Utilities;
using OrderEditor.Models;
using System.ComponentModel.DataAnnotations;

namespace OrderEditor.Core.Services;

public class OrderService : IOrderService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISaveFailureSimulator _saveFailureSimulator;

    public OrderService(
        IUnitOfWork unitOfWork,
        ISaveFailureSimulator saveFailureSimulator)
    {
        _unitOfWork = unitOfWork;
        _saveFailureSimulator = saveFailureSimulator;
    }

    public async Task<OrderDto> GetOrderAsync(Guid id)
    {
        var order = await _unitOfWork.Orders.GetByIdWithDetailsAsync(id);

        if (order is null)
        {
            throw new NotFoundException($"Order with ID '{id}' was not found.");
        }

        return MapToOrderDto(order);
    }

    public async Task<IEnumerable<ProductDto>> GetProductsAsync()
    {
        var products = await _unitOfWork.Products.GetAllAsync();

        return products.Select(product => new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            PriceInCents = product.PriceInCents
        });
    }

    public async Task<OrderDto> UpdateOrderAsync(Guid id, SaveOrderDto dto)
    {
        DtoValidator.Validate(dto);

        foreach (var item in dto.Items)
        {
            DtoValidator.Validate(item);

            if (item.ProductId == Guid.Empty)
            {
                throw new ValidationException("Product ID cannot be empty.");
            }
        }

        var duplicateProduct = dto.Items
            .GroupBy(item => item.ProductId)
            .FirstOrDefault(group => group.Count() > 1);

        if (duplicateProduct is not null)
        {
            throw new ValidationException(
                $"Product '{duplicateProduct.Key}' appears more than once.");
        }

        var order = await _unitOfWork.Orders.GetByIdWithDetailsAsync(id);

        if (order is null)
        {
            throw new NotFoundException($"Order with ID '{id}' was not found.");
        }

        var productIds = dto.Items
            .Select(item => item.ProductId)
            .ToList();

        var products = (await _unitOfWork.Products.GetByIdsAsync(productIds))
            .ToList();

        if (products.Count != productIds.Count)
        {
            var foundProductIds = products
                .Select(product => product.Id)
                .ToHashSet();

            var missingProductIds = productIds
                .Where(productId => !foundProductIds.Contains(productId));

            throw new NotFoundException(
                $"The following products were not found: {string.Join(", ", missingProductIds)}");
        }

        if (_saveFailureSimulator.ShouldFail())
        {
            throw new SimulatedSaveException(
                "The save operation failed intentionally. Please try again.");
        }

        var productsById = products.ToDictionary(product => product.Id);

        var newOrderItems = dto.Items.Select(item =>
        {
            var product = productsById[item.ProductId];

            return new OrderItem
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                ProductId = product.Id,
                Product = product,
                Quantity = item.Quantity,
                UnitPriceInCents = product.PriceInCents
            };
        }).ToList();

        order.Items.Clear();

        foreach (var item in newOrderItems)
        {
            await _unitOfWork.OrderItems.AddAsync(item);
        }

        await _unitOfWork.CompleteAsync();

        return MapToOrderDto(order);
    }

    private static OrderDto MapToOrderDto(Order order)
    {
        var items = order.Items.Select(item => new OrderItemDto
        {
            ProductId = item.ProductId,
            ProductName = item.Product.Name,
            Quantity = item.Quantity,
            UnitPriceInCents = item.UnitPriceInCents,
            LineTotalInCents = item.Quantity * item.UnitPriceInCents
        }).ToList();

        return new OrderDto
        {
            Id = order.Id,
            OrderDate = order.OrderDate,
            Customer = new CustomerDto
            {
                Id = order.Customer.Id,
                Name = order.Customer.Name,
                Email = order.Customer.Email
            },
            Items = items,
            TotalInCents = items.Sum(item => item.LineTotalInCents)
        };
    }
}