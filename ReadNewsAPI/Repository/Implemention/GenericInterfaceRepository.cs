using Microsoft.EntityFrameworkCore;
using ReadNewsAPI.DbContexts;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace ReadNewsAPI.Repository.Implemention;

public class GenericInterfaceRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : class
{
    private readonly NewsDbContext _context;
    private readonly ILogger<GenericInterfaceRepository<TEntity, TKey>> _logger;
    protected readonly DbSet<TEntity> _dbSet;
    public GenericInterfaceRepository(NewsDbContext context, ILogger<GenericInterfaceRepository<TEntity, TKey>> logger)
    {
        _context = context;
        _logger = logger;
        _dbSet = _context.Set<TEntity>();
    }
    public NewsDbContext Context { get { return _context; } }
    public ILogger<GenericInterfaceRepository<TEntity, TKey>> Logger => _logger;


    public virtual async Task<IEnumerable<TEntity>> GetAllAsync()
    {
        return await _dbSet.AsNoTracking().ToListAsync();
    }

    public virtual async Task<TEntity?> FindByIdAsync(TKey id)
    {
        return await _dbSet.FindAsync(id);
    }

    public virtual async Task<bool> CreateAsync(TEntity entity)
    {
        var result = await _dbSet.AddAsync(entity);

        if (result.State == EntityState.Added)
        {
            return true;
        }
        return false;
    }

    public virtual async Task<bool> UpdateAsync(TEntity entity)
    {
        return await Task.Run(() => _dbSet.Update(entity).State == EntityState.Modified);
    }

    public virtual async Task<bool> DeleteAsync(TEntity entity)
    {
        return await Task.Run(()=> _dbSet.Remove(entity).State == EntityState.Deleted);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }


    public virtual async Task<TEntity?> GetByAsync(Func<TEntity, bool> predicate)
    {
        return await Task.Run(() => _dbSet.FirstOrDefault(predicate));
    }

    public virtual IQueryable<TEntity> GetAllByAsync<TProperty>(
        Expression<Func<TEntity, TProperty>> propertySelector,
        TProperty value,
        Expression<Func<TEntity, object?>>[]? navigationProperties)
    {
        var parameter = Expression.Parameter(typeof(TEntity), "x");

        var body = Expression.Equal(
            Expression.Invoke(propertySelector, parameter),
            Expression.Constant(value, typeof(TProperty))
            );
        var lambda = Expression.Lambda<Func<TEntity, bool>>(body, parameter);

        IQueryable<TEntity> query = _dbSet.Where(lambda);

        if(navigationProperties !=null && navigationProperties.Length > 0)
        {
            foreach(var navigationProperty in navigationProperties)
            {
               if(navigationProperty != null) query = query.Include(navigationProperty);
            }
            query = query.AsSplitQuery();
        }

        return query.AsNoTracking();
    }

    /// <summary>
    /// Retrieves all entities of type TEntity that satisfy the specified predicate, 
    /// optionally including related navigation properties.
    /// </summary>
    public virtual IQueryable<TEntity> GetAllBy<TProperty>(
    Expression<Func<TEntity, bool>> predicate,
    bool includeSplitQuery = false,
    params Expression<Func<TEntity, object?>>[]? navigationProperties)
    {

        ArgumentNullException.ThrowIfNull(predicate);

        if (_dbSet == null)
            throw new ArgumentNullException(nameof(_dbSet));

        IQueryable<TEntity> query = _dbSet.Where(predicate);

        if (navigationProperties != null && navigationProperties.Length > 0)
        {
            foreach (var navigationProperty in navigationProperties)
            {
                if (navigationProperty != null) query = query.Include(navigationProperty);
            }
            if (includeSplitQuery) query = query.AsSplitQuery();
        }

        return query;
    }
}
