using LINQ_Assignment02.Models;

namespace LINQ_Assignment02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var products = new List<Products>
            {
                new Products {ProductID = 10, Name = "Salmon", Category = "Seafood", Price = 200, UnitsInStock = 5 },
                new Products {ProductID = 11, Name = "Tuna", Category = "Seafood", Price = 10, UnitsInStock = 0 },
                new Products {ProductID = 12, Name = "Shrimp", Category = "Seafood", Price = 120, UnitsInStock = 8 },
                new Products {ProductID = 13, Name = "Crab", Category = "Seafood", Price = 180, UnitsInStock = 3 },
                new Products {ProductID = 14, Name = "Beef", Category = "Meat", Price = 300, UnitsInStock = 10 },
                new Products {ProductID = 15, Name = "Chicken", Category = "Meat", Price = 150, UnitsInStock = 12 },
                new Products {ProductID = 16, Name = "Lamb", Category = "Meat", Price = 250, UnitsInStock = 4 },
                new Products {ProductID = 17, Name = "Pork", Category = "Meat", Price = 220, UnitsInStock = 6 },
                new Products {ProductID = 18, Name = "Ketchup", Category = "Condiments", Price = 25, UnitsInStock = 15 },
                new Products {ProductID = 19, Name = "Mustard", Category = "Condiments", Price = 30, UnitsInStock = 20 },
                new Products {ProductID = 20, Name = "Mayonnaise", Category = "Condiments", Price = 40, UnitsInStock = 7 },
                new Products {ProductID = 21, Name = "Soy Sauce", Category = "Condiments", Price = 35, UnitsInStock = 9 },
                new Products {ProductID = 22, Name = "Coffee", Category = "Beverages", Price = 80, UnitsInStock = 50 },
                new Products {ProductID = 23, Name = "Tea", Category = "Beverages", Price = 60, UnitsInStock = 30 },
                new Products {ProductID = 24, Name = "Juice", Category = "Beverages", Price = 90, UnitsInStock = 25 },
                new Products {ProductID = 25, Name = "Soda", Category = "Beverages", Price = 40, UnitsInStock = 40 },
                new Products { Name = "Juice", Category = "Beverages", Price = 90, UnitsInStock = 25 },
                        };
            var customers = new List<Customer>
                {
                    new Customer { CustomerID = "C1", Country = "USA" , CompayName = "Company A" },
                    new Customer { CustomerID = "C2", Country = "USA", CompayName = "Company B" },
                    new Customer { CustomerID = "C3", Country = "UK", CompayName = "Company C" },
                    new Customer { CustomerID = "C4", Country = "UK", CompayName = "Company D" },
                    new Customer { CustomerID = "C5", Country = "Germany", CompayName = "Company E" },
                    new Customer { CustomerID = "C6", Country = "Germany", CompayName = "Company F" }
                };
            var orders = new List<Order>
            {
                new Order { CustomerID = "C1", OrderValue = 1000 },
                new Order { CustomerID = "C1", OrderValue = 500 },
                new Order { CustomerID = "C2", OrderValue = 2000 },
                new Order { CustomerID = "C3", OrderValue = 1500 },
                new Order { CustomerID = "C3", OrderValue = 500 },
                new Order { CustomerID = "C4", OrderValue = 3000 },
                new Order { CustomerID = "C5", OrderValue = 1200 },
                new Order { CustomerID = "C5", OrderValue = 800 },
                new Order { CustomerID = "C6", OrderValue = 2500 }
            };
            /*-----------------------------------------------------------*/
            var result = products.OrderByDescending(p => p.Price).Take(3);

            foreach (var p in result)
            {
                Console.WriteLine($"{p.Name} - {p.Price}");
            }
            Console.WriteLine();
            /*-----------------------------------------------------------*/
            int pageSize = 5;
            int pageNumber = 2;

            var result02 = products
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize);

            foreach (var p in result02)
            {
                Console.WriteLine($"{p.Name} - {p.Price}");
            }
            Console.WriteLine();
            /*-----------------------------------------------------------*/
            var result03 = products.OrderBy(p => p.Price).TakeWhile(p => p.Price < 25);

            foreach (var p in result03)
            {
                Console.WriteLine($"{p.Name} - {p.Price}");
            }
            Console.WriteLine();
            /*-----------------------------------------------------------*/
            bool result04 = products.All(p => p.Category != "Seafood" || p.UnitsInStock > 0);
            Console.WriteLine(result04);
            Console.WriteLine();
            /*-----------------------------------------------------------*/
            int[] ids = { 3, 9, 13, 18 };
            bool result05 = ids.Contains(9);

            Console.WriteLine(result05);
            Console.WriteLine();
            /*-----------------------------------------------------------*/
            var result06 = products.GroupBy(p => p.Category);

            foreach (var group in result06)
            {
                Console.WriteLine($"{group.Key} - Count: {group.Count()}");
            }
            Console.WriteLine();
            /*-----------------------------------------------------------*/
            var result07 = products.GroupBy(p => p.Category).Select(g => new
            {
                Category = g.Key,
                ProductNames = g.Select(p => p.Name)
            });
            foreach (var group in result07)
            {
                Console.WriteLine(group.Category);

                foreach (var name in group.ProductNames)
                {
                    Console.WriteLine($" - {name}");
                }
                Console.WriteLine();
                /*-----------------------------------------------------------*/
                var result08 = products.GroupBy(p => p.Category).Where(g => g.Count() > 3).Select(g => g.Key);
                foreach (var category in result08)
                {
                    Console.WriteLine(category);
                }
                Console.WriteLine();
                /*-----------------------------------------------------------*/
                var result09 =
                from c in customers
                join o in orders on c.CustomerID equals o.CustomerID
                group o by c.Country into g
                select new
                {
                    Country = g.Key,
                    Count = g.Count(),
                    TotalOrderValue = g.Sum(x => x.OrderValue)
                };
                foreach (var item in result09)
                {
                    Console.WriteLine($"{item.Country} - {item.Count} - {item.TotalOrderValue}");
                }
                Console.WriteLine();
                /*-----------------------------------------------------------*/
                var result10 = products.Sum(p => p.UnitsInStock);
                Console.WriteLine(result10);
                Console.WriteLine();
                /*-----------------------------------------------------------*/
                var cheapest = products.Min(p => p.Price);
                var mostExpensive = products.Max(p => p.Price);
                Console.WriteLine($"Cheapest: {cheapest}");
                Console.WriteLine($"Most Expensive: {mostExpensive}");
                Console.WriteLine();
                /*-----------------------------------------------------------*/
                var result11 = products.Select(p => p.Category).Distinct();
                foreach (var category in result11)
                {
                    Console.WriteLine(category);
                }
                Console.WriteLine();
                /*-----------------------------------------------------------*/
                int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
                int[] setB = { 3, 6, 9, 12, 15, 13 };
                var result12 = setA.Except(setB);

                foreach (var item in result12)
                {
                    Console.WriteLine(item);
                }
                Console.WriteLine();
                /*-----------------------------------------------------------*/
                string[] list1 = { "Germany", "France", "UK", "Spain" };
                string[] list2 = { "france", "SPAIN", "Italy" };
                var result13 = list1.Where(x => !list2
                .Any(y => y.Equals(x, StringComparison.OrdinalIgnoreCase)));
                foreach (var item in result13)
                {
                    Console.WriteLine(item);
                }
                Console.WriteLine();
                /*-----------------------------------------------------------*/
                var dict = products.ToDictionary(p => p.ProductID);
                if (dict.TryGetValue(18, out var product))
                {
                    Console.WriteLine($"{product.Name} - {product.Price}");
                }
                else
                {
                    Console.WriteLine("Product not found");
                }
                Console.WriteLine();
                /*-----------------------------------------------------------*/
                var product02 = products.FirstOrDefault(p => p.Price > 50);

                if (product02 != null)
                {
                    Console.WriteLine($"{product02.Name} - {product02.Price}");
                }
                else
                {
                    Console.WriteLine("No product found");
                }
                Console.WriteLine();
                /*-----------------------------------------------------------*/
                var product03 = products.FirstOrDefault(p => p.Price > 500);

                if (product03 != null)
                {
                    Console.WriteLine($"{product03.Name} - {product03.Price}");
                }
                else
                {
                    Console.WriteLine("No product found");
                }
                Console.WriteLine();
                /*-----------------------------------------------------------*/
                var result15 = Enumerable.Range(1, 10)
                .Select(x => new
                {
                    Number = x,
                    Result = 7 * x
                });
                foreach (var item in result15)
                {
                    Console.WriteLine($"7 x {item.Number} = {item.Result}");
                }
                Console.WriteLine();
                /*-----------------------------------------------------------*/
                var result16 = Enumerable.Range(1, 30)
                    .Where(x => x % 2 == 0);

                foreach (var num in result16)
                {
                    Console.WriteLine(num);
                }
                Console.WriteLine();
                /*-----------------------------------------------------------*/
                var productNames = products
                    .Take(3)
                    .Select(p => p.Name);

                var customerNames = customers
                    .Take(3)
                    .Select(c => c.CompayName);

                var result17 = productNames.Concat(customerNames);

                foreach (var item in result17)
                {
                    Console.WriteLine(item);
                }
                Console.WriteLine();
                /*-----------------------------------------------------------*/
                var result18 = products.Select(p => p.Name).Zip(customers.Select(c => c.CompayName),(product, customer) => $"{product} sold to {customer}");
                foreach (var item in result18)
                {
                    Console.WriteLine(item);
                }


            }
        }
    }
}
