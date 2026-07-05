using System.Linq.Expressions;

namespace ProductManagementPanel.Repositories;

/// <summary>
/// Lightweight generic repository. Deliberately thin: it exposes IQueryable
/// so services can still compose efficient, translated LINQ (filtering,
/// paging, projection) rather than pulling whole tables into memory.
/// This gives us the testability/seam of a repository without the classic
/// "leaky abstraction that reimplements EF badly" trap.
/// </summary>
public interface IRepository<T> where T : class
{
    IQueryable<T> Query();
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    void Update(T entity);
    void Remove(T entity);
    Task<int> SaveChangesAsync();
    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
}
