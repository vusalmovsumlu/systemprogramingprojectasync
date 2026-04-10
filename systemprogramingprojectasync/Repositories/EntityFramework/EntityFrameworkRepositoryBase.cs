using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using systemprogramingprojectasync.Enteties.Abstarct;

namespace systemprogramingprojectasync.Repositories.EntityFramework;

public class EntityFrameworkRepositoryBase<TEntity, TContext>
    : IEntityRepository<TEntity>
    where TEntity : class, IEntity, new()
    where TContext : DbContext
{
    private TContext _context;
    public EntityFrameworkRepositoryBase(TContext context)
    {
        _context = context;
    }
    public async Task<TEntity> AddAsync(TEntity entity)
    {
        var addedEntity = _context.Entry(entity);
        addedEntity.State = EntityState.Added;
        await _context.SaveChangesAsync();
        return addedEntity.Entity;
    }

    public async Task<bool> DeleteAsync(TEntity entity)
    {
        var deletedEntity = _context.Entry(entity);
        deletedEntity.State = EntityState.Deleted;
       return (await _context.SaveChangesAsync() > 0);
        
    }

    public Task<TEntity?> GetAsync(Expression<Func<TEntity, bool>> filter)
    {
        return _context.Set<TEntity>().FirstOrDefaultAsync(filter);
    }

    public async Task<List<TEntity>> GetListAsync(Expression<Func<TEntity, bool>> filter = null)
    {
       return filter == null ? await _context.Set<TEntity>().ToListAsync() 
            : await _context.Set<TEntity>().Where(filter).ToListAsync();
    }

    public async Task<TEntity> UpdateAsync(TEntity entity)
    {
        var updatedEntity = _context.Entry(entity);
        updatedEntity.State = EntityState.Modified;
        await _context.SaveChangesAsync();
        return updatedEntity.Entity;

    }
}
