using System.Linq.Expressions;
using systemprogramingprojectasync.DataAcces.Abstract;
using systemprogramingprojectasync.Enteties;
using systemprogramingprojectasync.Services.Abstract;

namespace systemprogramingprojectasync.Services.Concrete;

public class ProductSerive : IProductService
{
    private readonly IProductDal _productDal;
    public ProductSerive(IProductDal productDal)
    {
        productDal = _productDal;
    }
    public async Task<Product> AddAsync(Product entity)
    {
        return await _productDal.AddAsync(entity);
    }

    public async Task<bool> DeleteAsync(Product entity)
    {
        return await _productDal.DeleteAsync(entity);
    }

    public async Task<Product?> GetAsync(Expression<Func<Product, bool>> filter)
    {
        return await _productDal.GetAsync(filter);
    }

    public async Task<List<Product>> GetListAsync(Expression<Func<Product, bool>> filter = null)
    {
        return await _productDal.GetListAsync(filter);
    
    }

    public async Task<Product> UpdateAsync(Product entity)
    {
        return await _productDal.UpdateAsync(entity);
    }
}
