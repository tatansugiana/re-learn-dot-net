using System.Linq.Expressions;

namespace Module01.ModernCSharp.Data;

/// <summary>Simplified mirror of Pci.CommonLib.EFRepository.EntityFramework.Repository.IRepository&lt;T&gt;.</summary>
public interface IRepository<T> where T : class
{
    Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default);
    Task<T?> GetAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);
    Task<(List<T> Items, int TotalCount)> GetPagedAsync<TKey>(
        Expression<Func<T, TKey>> orderBy,
        Expression<Func<T, bool>>? filter = null,
        int page = 1,
        int pageSize = 100,
        bool orderByDescending = true,
        CancellationToken ct = default);
}

/// <summary>In-memory implementation backed by IQueryable&lt;T&gt; so Expression&lt;Func&lt;T, bool&gt;&gt; predicates execute like EF Core.</summary>
public sealed class InMemoryRepository<T> : IRepository<T> where T : class
{
    private readonly List<T> _store;

    public InMemoryRepository(IEnumerable<T> seed) => _store = seed.ToList();

    public Task<IEnumerable<T>> GetAllAsync(CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        return Task.FromResult<IEnumerable<T>>(_store.ToList());
    }

    public Task<T?> GetAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        var item = _store.AsQueryable().FirstOrDefault(predicate);
        return Task.FromResult(item);
    }

    public Task<(List<T> Items, int TotalCount)> GetPagedAsync<TKey>(
        Expression<Func<T, TKey>> orderBy,
        Expression<Func<T, bool>>? filter = null,
        int page = 1,
        int pageSize = 100,
        bool orderByDescending = true,
        CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();

        IQueryable<T> query = _store.AsQueryable();
        if (filter is not null)
        {
            query = query.Where(filter);
        }

        int totalCount = query.Count();
        query = orderByDescending
            ? query.OrderByDescending(orderBy)
            : query.OrderBy(orderBy);

        var items = query
            .Skip(Math.Max(0, page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Task.FromResult((items, totalCount));
    }
}
