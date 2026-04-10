using System;
using systemprogramingprojectasync.DataAcces.Concrete.EntityFramework;
using systemprogramingprojectasync.Enteties;
using systemprogramingprojectasync.Services.Concrete;

namespace systemprogramingprojectasync
{
    internal class Program
    {
        static async Task StartAsync()
        {
            var context = new Data.StepDbCOntext();
            var productDal = new ProductDal(context);
            var productService = new ProductSerive(productDal);
            var products = await productService.GetListAsync();
            //var newProduct = new Product
            //{
            //    Name = "Samsung Tab S9",
            //    Description = "Good Tablet",
            //    Price = 1250,
            //    Quatity = 200
            //};

            //await productService.AddAsync(newProduct);
            foreach (var product in products)
            {
                Console.WriteLine(product.Name);
            }
        }
        static async void Caller()
        {
            await StartAsync();
        }
        static void Main(string[] args)
        {
            Caller();
            Console.ReadLine();
        }
    }
}
