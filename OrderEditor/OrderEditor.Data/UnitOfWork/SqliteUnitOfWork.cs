using OrderEditor.Core.Interfaces;
using OrderEditor.Core.Interfaces.Repositories;
using OrderEditor.Data.Context;
using OrderEditor.Data.Repositories.Sqlite;
using OrderEditor.Models;

namespace OrderEditor.Data.UnitOfWork;

public class SqliteUnitOfWork : IUnitOfWork
{
    private readonly OrderEditorDbContext _context;

    public IOrderRepository Orders { get; }
    public IProductRepository Products { get; }
    public IRepository<OrderItem> OrderItems { get; }

    public SqliteUnitOfWork(OrderEditorDbContext context)
    {
        _context = context;

        Orders = new OrderRepository(context);
        Products = new ProductRepository(context);
        OrderItems = new Repository<OrderItem>(context);
    }

    public async Task<int> CompleteAsync()
    {
        return await _context.SaveChangesAsync();
    }
}