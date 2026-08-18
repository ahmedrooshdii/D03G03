using D03G02II.Data;
using Microsoft.EntityFrameworkCore;

var context = new ShopContext();

var result = (from p in context.Products//.Include(P => P.Category)
             where p.UnitsInStock > 0
             select new {p.ProductName, p.Category.CategoryName}).FirstOrDefault();

var cat = result.CategoryName;

Console.WriteLine(result);
Console.WriteLine(cat);



