using System.Linq.Expressions;

namespace JobPortal.API.Repositories.Interfaces;

/// <summary>
/// A generic contract that every repository must satisfy.
///
/// Why the Repository Pattern?
///   • Decouples business logic (Services) from data access (EF Core).
///   • Makes unit testing easy — swap the real repo for a fake/mock.
///   • If we ever migrate from MySQL to PostgreSQL, only the repository
///     implementations change — zero service or controller changes.
///
/// TEntity is constrained to class to avoid value-type errors.
/// </summary>
public interface IGenericRepository<TEntity> where TEntity : class
{
    // ── Reads ──────────────────────────────────────────────────────────────
    Task<TEntity?> GetByIdAsync(int id);

    Task<IEnumerable<TEntity>> GetAllAsync();

    /// <summary>
    /// Find with a flexible predicate — e.g. repo.FindAsync(u => u.Email == email)
    /// </summary>
    Task<IEnumerable<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate);

    Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate);

    Task<bool> ExistsAsync(Expression<Func<TEntity, bool>> predicate);

    Task<int> CountAsync(Expression<Func<TEntity, bool>>? predicate = null);

    // ── IQueryable passthrough ─────────────────────────────────────────────
    // Exposes the raw IQueryable so services can build complex LINQ chains
    // (e.g., pagination, joins) without N+1 query problems.
    IQueryable<TEntity> Query();

    // ── Writes ─────────────────────────────────────────────────────────────
    Task AddAsync(TEntity entity);
    Task AddRangeAsync(IEnumerable<TEntity> entities);
    void Update(TEntity entity);
    void Remove(TEntity entity);
    void RemoveRange(IEnumerable<TEntity> entities);
}
