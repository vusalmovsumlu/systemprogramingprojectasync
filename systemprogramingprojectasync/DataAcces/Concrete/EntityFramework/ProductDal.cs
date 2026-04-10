using systemprogramingprojectasync.Data;
using systemprogramingprojectasync.DataAcces.Abstract;
using systemprogramingprojectasync.Enteties;
using systemprogramingprojectasync.Repositories.EntityFramework;

namespace systemprogramingprojectasync.DataAcces.Concrete.EntityFramework;

public class ProductDal : EntityFrameworkRepositoryBase<Product, StepDbCOntext>, IProductDal
{
    public ProductDal(StepDbCOntext context) : base(context)
    {

    }

}
