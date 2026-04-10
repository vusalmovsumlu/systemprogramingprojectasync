using systemprogramingprojectasync.Enteties.Abstarct;

namespace systemprogramingprojectasync.Enteties;

public class Category : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    //public List<Product> Products { get; set; }
}
