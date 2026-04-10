using System.Linq.Expressions;
using systemprogramingprojectasync.Enteties;

namespace systemprogramingprojectasync.Services.Abstract;

public interface ICategoryService
{
    Task<Category?> GetAsync(Expression<Func<Category, bool>> filter);
    Task<List<Category>> GetListAsync(Expression<Func<Category, bool>> filter = null);
    Task<Category> AddAsync(Category entity);
    Task<Category> UpdateAsync(Category entity);
    Task<bool> DeleteAsync(Category entity);
}
