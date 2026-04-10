using systemprogramingprojectasync.Data;
using systemprogramingprojectasync.DataAcces.Abstract;
using systemprogramingprojectasync.Enteties;
using systemprogramingprojectasync.Repositories.EntityFramework;


namespace systemprogramingprojectasync.DataAcces.Concrete.EntityFramework;

public class CategoryDal : EntityFrameworkRepositoryBase<Category, StepDbCOntext>, ICategoryDal
{
    public CategoryDal(StepDbCOntext context) : base(context)
    {
    }
}
