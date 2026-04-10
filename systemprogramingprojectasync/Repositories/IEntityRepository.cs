using System.Linq.Expressions;
using systemprogramingprojectasync.Enteties.Abstarct;

namespace systemprogramingprojectasync.Repositories;

public interface IEntityRepository<T>where T : class,IEntity,new()
{
    Task<T?> GetAsync(Expression<Func<T, bool>> filter);
    Task<List<T>> GetListAsync(Expression<Func<T, bool>> filter = null);
    Task<T> AddAsync(T entity);
    Task<T> UpdateAsync(T entity);
    Task<bool> DeleteAsync(T entity);

}
