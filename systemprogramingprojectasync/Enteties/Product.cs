

using systemprogramingprojectasync.Enteties.Abstarct;

namespace systemprogramingprojectasync.Enteties;

public class Product : IEntity
{
    public int Id {  get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public int Quatity {  get; set; }
    //public Category Category { get; set; }
    //public int CategoryId { get; set; }

}
