using OrderEditor.Models;

namespace OrderEditor.Core.Interfaces.Repositories;

public interface IProductRepository : IRepository<Product>
{
    Task<IEnumerable<Product>> GetByIdsAsync(IEnumerable<Guid> ids);
}