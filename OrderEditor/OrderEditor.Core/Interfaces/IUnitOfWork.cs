using OrderEditor.Core.Interfaces.Repositories;
using OrderEditor.Models;

namespace OrderEditor.Core.Interfaces;

public interface IUnitOfWork
{
    IOrderRepository Orders { get; }

    IProductRepository Products { get; }

    IRepository<OrderItem> OrderItems { get; }

    Task<int> CompleteAsync();
}