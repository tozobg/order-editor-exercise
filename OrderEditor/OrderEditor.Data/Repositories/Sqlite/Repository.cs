using Microsoft.EntityFrameworkCore;
using OrderEditor.Core.Interfaces.Repositories;
using OrderEditor.Data.Context;

namespace OrderEditor.Data.Repositories.Sqlite;

public class Repository<T> : IRepository<T> where T : class
{
    protected readonly OrderEditorDbContext _context;
    protected readonly DbSet<T> _dbSet;

    public Repository(OrderEditorDbContext context)
    {
        _context = context;
        _dbSet = context.Set<T>();
    }

    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _dbSet.FindAsync(id);
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Update(T entity)
    {
        _dbSet.Update(entity);
    }

    public void Remove(T entity)
    {
        _dbSet.Remove(entity);
    }
}