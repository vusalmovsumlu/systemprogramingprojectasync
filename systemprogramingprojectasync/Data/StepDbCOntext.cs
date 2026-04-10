using Microsoft.EntityFrameworkCore;
using System;
using systemprogramingprojectasync.Enteties;
using static System.Net.Mime.MediaTypeNames;
namespace systemprogramingprojectasync.Data;

public class StepDbCOntext:DbContext
{
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=DESKTOP-AVKS5A7\\SQLEXPRESS;Initial Catalog=StepDb;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;");
    }

}
