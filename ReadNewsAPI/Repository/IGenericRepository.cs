
using System.Linq.Expressions;

public interface IGenericRepository<TEntity, TKey> where TEntity : class
{
    Task<bool> CreateAsync(TEntity entity);
    Task<bool> DeleteAsync(TEntity entity);
    Task<bool> UpdateAsync(TEntity entity);

    Task<IEnumerable<TEntity>> GetAllAsync();
    Task<TEntity?> FindByIdAsync(TKey id);

    Task<TEntity?> GetByAsync(Func<TEntity, bool> predicate);

    IQueryable<TEntity> GetAllByAsync<TProperty>(
        Expression<Func<TEntity, TProperty>> propertySelector,
        TProperty value,
        params Expression<Func<TEntity, object?>>[]? navigationProperties
        );

    IQueryable<TEntity> GetAllBy<TProperty>(
    Expression<Func<TEntity, bool>> predicate,
    bool includeSplitQuery = false,
    params Expression<Func<TEntity, object?>>[]? navigationProperties);

    Task SaveChangesAsync();
}
