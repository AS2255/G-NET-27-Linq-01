using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Assignment_01_linq.Data.Source;

namespace Assignment_01_linq
{
    internal class Program
    {
        static void Main()
        {
            #region task 1
            //Console.WriteLine("--- Seafood ---");
            //var seafoodProducts = ProductList
            //    .Where(p => p.Category == "Seafood");

            //foreach (var p in seafoodProducts)
            //    Console.WriteLine($"ProductName: {p.ProductName} - UnitPrice: {p.UnitPrice}");
            #endregion

            #region task 2
            //Console.WriteLine("--- Product Names ---");
            //var productNames = ProductList
            //    .Select(p => p.ProductName);

            //foreach (var name in productNames)
            //    Console.WriteLine(name);
            #endregion

            #region task 3
            //Console.WriteLine("--- Sorted by Price ---");
            //var sortedByPrice = ProductList
            //    .OrderBy(p => p.UnitPrice);

            //foreach (var p in sortedByPrice)
            //    Console.WriteLine($"ProductName: {p.ProductName} - UnitPrice: {p.UnitPrice}");
            #endregion

            #region task 4
            //Console.WriteLine("--- Mid-range Products ---");
            //var midRangeProducts = ProductList
            //    .Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);
            //foreach (var p in midRangeProducts)
            //    Console.WriteLine($"Name: {p.ProductName} -- UnitPrice: {p.UnitPrice}");

            #endregion

            #region task 5
            //Console.WriteLine("--- Condiments In Stock ---");
            //var condimentsInStock = ProductList
            //    .Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");
            //foreach (var p in condimentsInStock)
            //    Console.WriteLine($"Name: {p.ProductName} => UnitsInStock: {p.UnitsInStock}");
            #endregion

            #region task 6
            //Console.WriteLine("--- Product Stock Status ---");
            //var productStatus = ProductList
            //    .Select(p => new
            //    {
            //        Name = p.ProductName,
            //        Price = p.UnitPrice,
            //        StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            //    });

            //foreach (var p in productStatus)
            //    Console.WriteLine($"Name: {p.Name} -- Price: {p.Price} -- StockStatus: {p.StockStatus}");
            #endregion

            #region task 7
            //Console.WriteLine("--- Products with Index ---");
            //var productsWithIndex = ProductList
            //.Select((p, index) => new
            //{
            //    Position = index + 1,
            //    Name = p.ProductName
            //});

            //foreach (var p in productsWithIndex)
            //    Console.WriteLine($"{p.Position}. {p.Name}");
            #endregion

            #region task 8
            //Console.WriteLine("--- Sorted by Category and Price ---");
            //var sortedProducts = ProductList
            //    .OrderBy(p => p.Category)
            //    .ThenByDescending(p => p.UnitPrice);
            //foreach (var p in sortedProducts)
            //    Console.WriteLine($"Name: {p.ProductName} -- Category: {p.Category} -- UnitPrice: {p.UnitPrice}");
            #endregion

            #region task 9
            //Console.WriteLine("--- Beverages Sorted by Stock ---");
            //var beverages = ProductList
            //    .Where(p => p.Category == "Beverages")
            //    .OrderByDescending(p => p.UnitsInStock);

            //foreach (var p in beverages)
            //    Console.WriteLine($"Name: {p.ProductName} -- UnitsInStock: {p.UnitsInStock}");
            #endregion

            #region task 10
            //Console.WriteLine("--- Recent Orders ---");
            //var recentOrders =
            //    from c in CustomerList
            //    from o in c.Orders
            //    where o.OrderDate.Year >= 1997
            //    select new
            //    {
            //        c.CustomerID,
            //        o.OrderDate
            //    };

            //foreach (var o in recentOrders)
            //    Console.WriteLine($"CustomerID: {o.CustomerID} - {o.OrderDate}");
            #endregion

            #region task 11
            //Console.WriteLine("--- Product Names with Index ---");
            //ProductList
            //    .Select((p, i) => $"{i + 1}. {p.ProductName}")
            //    .ToList()
            //    .ForEach(Console.WriteLine);
            #endregion

            #region task 12
            //Console.WriteLine("--- Sorted Words ---");
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedWords = Arr
            //    .OrderBy(w => w.Length)
            //    .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (var word in sortedWords)
            //    Console.WriteLine(word);
            #endregion

            #region task 13
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var result = digits
            //    .Where(d => d.Length > 1 && d[1] == 'i')
            //    .Reverse();

            //foreach (var d in result)
            //    Console.WriteLine(d);
            #endregion

        }
    }
}
