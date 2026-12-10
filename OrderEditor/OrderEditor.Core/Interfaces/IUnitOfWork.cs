using OrderEditor.Core.Interfaces.Repositories;

namespace OrderEditor.Core.Interfaces;

public interface IUnitOfWork
{
    IOrderRepository Orders { get; }

    IProductRepository Products { get; }

    Task<int> CompleteAsync();
}