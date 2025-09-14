using DBfirst.Models;
using Microsoft.EntityFrameworkCore;

namespace DBfirst
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region demo
            //using NORTHWNDContext context = new NORTHWNDContext();
            //var res = context.Categories;
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item.CategoryName);
            //}
            //var cat = context.Categories.FromSqlRaw("Select * From Categories Where CategorId = 1");




            //var CatId = 1;

            //var cat_inter = context.Categories.FromSqlInterpolated($"Select * From Categories Where CategoryId = {CatId}");

            //if (cat_inter.Any())
            //{
            //    foreach (var c in cat_inter)
            //    {
            //        Console.WriteLine(c.CategoryName);
            //    }
            //}


            // var Result = context.Database.ExecuteSqlRaw("Update Categories Set CategoryName = 'Tea' where CategoryId = 1");

            //var Id = 1;
            //var Res = context.Database.ExecuteSqlInterpolated($"Update Categories Set CategoryName = 'Tea' where CategoryId = {Id}");
            //if (Res > 0) Console.WriteLine("Success");
            //else Console.WriteLine("Faild"); 
            #endregion
        }
    }
}
