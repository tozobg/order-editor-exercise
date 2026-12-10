
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using OrderEditor.Core.DTOs.Input;
using OrderEditor.Core.Exceptions;
using OrderEditor.Core.Interfaces.Services;
using OrderEditor.Core.Services;
using OrderEditor.Data.Context;
using OrderEditor.Data.UnitOfWork;
using OrderEditor.Models;
using System.ComponentModel.DataAnnotations;

namespace OrderEditor.Tests.Services;

[TestFixture]
public class OrderServiceTests
{
    private SqliteConnection _connection = null!;
    private OrderEditorDbContext _context = null!;

    private readonly Guid _customerId = Guid.NewGuid();
    private readonly Guid _orderId = Guid.NewGuid();
    private readonly Guid _productId = Guid.NewGuid();

    [SetUp]
    public async Task SetUp()
    {
        // Keep the in-memory SQLite database alive for the test.
        _connection = new SqliteConnection("Data Source=:memory:");
        await _connection.OpenAsync();

        var options = new DbContextOptionsBuilder<OrderEditorDbContext>()
            .UseSqlite(_connection)
            .Options;

        _context = new OrderEditorDbContext(options);

        await _context.Database.EnsureCreatedAsync();

        var customer = new Customer
        {
            Id = _customerId,
            Name = "Test Customer",
            Email = "test@example.com"
        };

        var product = new Product
        {
            Id = _productId,
            Name = "Test Product",
            PriceInCents = 2500
        };

        var order = new Order
        {
            Id = _orderId,
            CustomerId = _customerId,
            Customer = customer,
            OrderDate = DateTime.UtcNow
        };

        order.Items.Add(new OrderItem
        {
            OrderId = _orderId,
            ProductId = _productId,
            Product = product,
            Quantity = 2,
            UnitPriceInCents = 2500
        });

        _context.Customers.Add(customer);
        _context.Products.Add(product);
        _context.Orders.Add(order);

        await _context.SaveChangesAsync();
    }

    [Test]
    public async Task UpdateOrderAsync_WhenSaveFails_LeavesExistingOrderUnchanged()
    {
        // Arrange
        var unitOfWork = new SqliteUnitOfWork(_context);
        var failureSimulator = new TestSaveFailureSimulator(shouldFail: true);
        var service = new OrderService(unitOfWork, failureSimulator);

        var request = new SaveOrderDto
        {
            Items =
            [
                new OrderItemInputDto
                {
                    ProductId = _productId,
                    Quantity = 5
                }
            ]
        };

        // Act & Assert
        Assert.ThrowsAsync<SimulatedSaveException>(
            async () => await service.UpdateOrderAsync(_orderId, request));

        // Verify persisted data using a fresh DbContext.
        var options = new DbContextOptionsBuilder<OrderEditorDbContext>()
            .UseSqlite(_connection)
            .Options;

        await using var verificationContext = new OrderEditorDbContext(options);

        var savedItem = await verificationContext.OrderItems
            .SingleAsync(item => item.OrderId == _orderId);

        Assert.That(savedItem.Quantity, Is.EqualTo(2));
    }

    [Test]
    public async Task UpdateOrderAsync_WhenSuccessful_UsesCatalogPriceAndUpdatesOrder()
    {
        // Arrange
        var product = await _context.Products.FindAsync(_productId);
        product!.PriceInCents = 3000;
        await _context.SaveChangesAsync();

        var unitOfWork = new SqliteUnitOfWork(_context);
        var failureSimulator = new TestSaveFailureSimulator(shouldFail: false);
        var service = new OrderService(unitOfWork, failureSimulator);

        var request = new SaveOrderDto
        {
            Items =
            [
                new OrderItemInputDto
            {
                ProductId = _productId,
                Quantity = 5
            }
            ]
        };

        // Act
        var result = await service.UpdateOrderAsync(_orderId, request);

        // Assert
        Assert.That(result.Items, Has.Count.EqualTo(1));
        Assert.That(result.Items[0].Quantity, Is.EqualTo(5));
        Assert.That(result.Items[0].UnitPriceInCents, Is.EqualTo(3000));
        Assert.That(result.TotalInCents, Is.EqualTo(15000));
    }

    [Test]
    public void UpdateOrderAsync_WhenProductsAreDuplicated_ThrowsValidationException()
    {
        // Arrange
        var unitOfWork = new SqliteUnitOfWork(_context);
        var failureSimulator = new TestSaveFailureSimulator(shouldFail: false);
        var service = new OrderService(unitOfWork, failureSimulator);

        var request = new SaveOrderDto
        {
            Items =
            [
                new OrderItemInputDto
            {
                ProductId = _productId,
                Quantity = 2
            },
            new OrderItemInputDto
            {
                ProductId = _productId,
                Quantity = 3
            }
            ]
        };

        // Act & Assert
        Assert.ThrowsAsync<ValidationException>(
            async () => await service.UpdateOrderAsync(_orderId, request));
    }

    [Test]
    public void UpdateOrderAsync_WhenQuantityIsZero_ThrowsValidationException()
    {
        // Arrange
        var unitOfWork = new SqliteUnitOfWork(_context);
        var failureSimulator = new TestSaveFailureSimulator(shouldFail: false);
        var service = new OrderService(unitOfWork, failureSimulator);

        var request = new SaveOrderDto
        {
            Items =
            [
                new OrderItemInputDto
            {
                ProductId = _productId,
                Quantity = 0
            }
            ]
        };

        // Act & Assert
        Assert.ThrowsAsync<ValidationException>(
            async () => await service.UpdateOrderAsync(_orderId, request));
    }

    [Test]
    public void UpdateOrderAsync_WhenProductDoesNotExist_ThrowsNotFoundException()
    {
        // Arrange
        var unitOfWork = new SqliteUnitOfWork(_context);
        var failureSimulator = new TestSaveFailureSimulator(shouldFail: false);
        var service = new OrderService(unitOfWork, failureSimulator);

        var request = new SaveOrderDto
        {
            Items =
            [
                new OrderItemInputDto
            {
                ProductId = Guid.NewGuid(),
                Quantity = 1
            }
            ]
        };

        // Act & Assert
        Assert.ThrowsAsync<NotFoundException>(
            async () => await service.UpdateOrderAsync(_orderId, request));
    }

    [TearDown]
    public async Task TearDown()
    {
        await _context.DisposeAsync();
        await _connection.DisposeAsync();
    }
}

internal class TestSaveFailureSimulator(bool shouldFail)
    : ISaveFailureSimulator
{
    public bool ShouldFail() => shouldFail;
}