namespace LInqu1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var ProductList = new List<Product>
        {
            new Product { ProductName = "Chai", Category = "Beverages", UnitPrice = 18, UnitsInStock = 39 },
            new Product { ProductName = "Chang", Category = "Beverages", UnitPrice = 19, UnitsInStock = 17 },
            new Product { ProductName = "Aniseed Syrup", Category = "Condiments", UnitPrice = 10, UnitsInStock = 13 },
            new Product { ProductName = "Chef Anton's Cajun Seasoning", Category = "Condiments", UnitPrice = 22, UnitsInStock = 53 },
            new Product { ProductName = "Ikura", Category = "Seafood", UnitPrice = 31, UnitsInStock = 20 },
            new Product { ProductName = "Konbu", Category = "Seafood", UnitPrice = 6, UnitsInStock = 24 },
            new Product { ProductName = "Tofu", Category = "Produce", UnitPrice = 23.25m, UnitsInStock = 35 },
            new Product { ProductName = "Pavlova", Category = "Confections", UnitPrice = 17.45m, UnitsInStock = 29 },
            new Product { ProductName = "Alice Mutton", Category = "Meat/Poultry", UnitPrice = 39, UnitsInStock = 0 }
        };

            #region Q1
            var q1 = ProductList.Where(p => p.Category == "Seafood");
            foreach (var p in q1)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            #endregion

            #region Q2
            var q2 = ProductList.Select(p => p.ProductName);
            foreach (var name in q2)
                Console.WriteLine(name);
            #endregion

            #region Q3
            var q3 = ProductList.OrderBy(p => p.UnitPrice);
            foreach (var p in q3)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            #endregion

            #region Q4
            var q4 = ProductList.Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);
            foreach (var p in q4)
                Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");
            #endregion

            #region Q5
            var q5 = ProductList.Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");
            foreach (var p in q5)
                Console.WriteLine(p.ProductName);
            #endregion

            #region Q6
            var q6 = ProductList.Select(p => new
            {
                Name = p.ProductName,
                Price = p.UnitPrice,
                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            });

            foreach (var p in q6)
                Console.WriteLine($"{p.Name} - {p.Price} - {p.StockStatus}");
            #endregion

            #region Q7
            var q7 = ProductList.Select((p, index) => new { Index = index + 1, Name = p.ProductName });
            foreach (var item in q7)
                Console.WriteLine($"{item.Index}. {item.Name}");
            #endregion

            #region Q8
            var q8 = ProductList
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.UnitPrice);

            foreach (var p in q8)
                Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");
            #endregion

            #region Q9
            var q9 = ProductList
                .Where(p => p.Category == "Beverages")
                .OrderByDescending(p => p.UnitsInStock);

            foreach (var p in q9)
                Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");
            #endregion

            #region Q10
            var q10 = from c in CustomerList
                      from o in c.Orders
                      where o.OrderDate.Year >= 1997
                      select new
                      {
                          c.CustomerID,
                          o.OrderDate
                      };

            foreach (var item in q10)
                Console.WriteLine($"{item.CustomerID} - {item.OrderDate}");
            #endregion

            #region Q11
            var q11 = ProductList.Select((p, index) => new { Index = index + 1, Name = p.ProductName });
            foreach (var item in q11)
                Console.WriteLine($"{item.Index}. {item.Name}");
            #endregion

            #region Q12
            string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var q12 = Arr
                .OrderBy(w => w.Length)
                .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            foreach (var w in q12)
                Console.WriteLine(w);
            #endregion

            #region Q13
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var q13 = digits
                .Where(d => d.Length > 1 && d[1] == 'i')
                .Reverse();

            foreach (var d in q13)
                Console.WriteLine(d);
            #endregion
        }
    }
}
