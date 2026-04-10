using System.Linq.Expressions;
using systemprogramingprojectasync.Enteties;

namespace systemprogramingprojectasync.Services.Abstract;

public interface IProductService
{
    Task<Product?> GetAsync(Expression<Func<Product, bool>> filter);
    Task<List<Product>> GetListAsync(Expression<Func<Product, bool>> filter = null);
    Task<Product> AddAsync(Product entity);
    Task<Product> UpdateAsync(Product entity);
    Task<bool> DeleteAsync(Product entity);

}
