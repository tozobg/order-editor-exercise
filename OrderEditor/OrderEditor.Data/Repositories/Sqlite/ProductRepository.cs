using Microsoft.EntityFrameworkCore;
using OrderEditor.Core.Interfaces.Repositories;
using OrderEditor.Data.Context;
using OrderEditor.Models;

namespace OrderEditor.Data.Repositories.Sqlite;

public class ProductRepository : Repository<Product>, IProductRepository
{
    public ProductRepository(OrderEditorDbContext context)
        : base(context)
    {
    }

    public async Task<IEnumerable<Product>> GetByIdsAsync(IEnumerable<Guid> ids)
    {
        return await _context.Products
            .Where(product => ids.Contains(product.Id))
            .ToListAsync();
    }
}