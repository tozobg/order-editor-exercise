using Microsoft.EntityFrameworkCore;
using OrderEditor.Models;

namespace OrderEditor.Data.Context;

public class OrderEditorDbContext : DbContext
{
    public OrderEditorDbContext(DbContextOptions<OrderEditorDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();

    public DbSet<Order> Orders => Set<Order>();

    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(OrderEditorDbContext).Assembly);
    }
}