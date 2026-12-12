using Microsoft.EntityFrameworkCore;
using ProductCatalog.Api.Data;

namespace ProductCatalog.Api.Repositories;

/// <summary>Абстракция доступа к данным (паттерн Repository).</summary>
public interface IRepository<T> where T : class
{
    IQueryable<T> Query();
    ValueTask<T?> FindAsync(int id, CancellationToken ct = default);
    Task AddAsync(T entity, CancellationToken ct = default);
    void Remove(T entity);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}

public class Repository<T>(AppDbContext db) : IRepository<T> where T : class
{
    private readonly DbSet<T> _set = db.Set<T>();

    public IQueryable<T> Query() => _set;

    public ValueTask<T?> FindAsync(int id, CancellationToken ct = default) =>
        _set.FindAsync(new object[] { id }, ct);

    public async Task AddAsync(T entity, CancellationToken ct = default) =>
        await _set.AddAsync(entity, ct);

    public void Remove(T entity) => _set.Remove(entity);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) =>
        db.SaveChangesAsync(ct);
}
