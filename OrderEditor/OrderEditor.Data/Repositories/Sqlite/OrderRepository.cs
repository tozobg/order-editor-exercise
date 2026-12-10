using Microsoft.EntityFrameworkCore;
using OrderEditor.Core.Interfaces.Repositories;
using OrderEditor.Data.Context;
using OrderEditor.Models;

namespace OrderEditor.Data.Repositories.Sqlite;

public class OrderRepository : Repository<Order>, IOrderRepository
{
    public OrderRepository(OrderEditorDbContext context)
        : base(context)
    {
    }

    public async Task<Order?> GetByIdWithDetailsAsync(Guid id)
    {
        return await _context.Orders
            .Include(order => order.Customer)
            .Include(order => order.Items)
                .ThenInclude(item => item.Product)
            .FirstOrDefaultAsync(order => order.Id == id);
    }
}