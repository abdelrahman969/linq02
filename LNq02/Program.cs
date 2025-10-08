

////--------------------------------------------------------LINQ - Aggregate Operators -------------------------------------------------------------

////using System;
////using System.Collections.Generic;
////using System.Linq;

////class Product
////{
////    public string ProductName { get; set; }
////    public int UnitsInStock { get; set; }
////    public decimal UnitPrice { get; set; }
////    public string Category { get; set; }
////}

////class Program
////{
////    static void Main()
////    {
////        var products = new List<Product>
////        {
////            new Product { ProductName = "Laptop", UnitsInStock = 5, UnitPrice = 1200.00m, Category = "Electronics" },
////            new Product { ProductName = "Mouse", UnitsInStock = 10, UnitPrice = 25.00m, Category = "Electronics" },
////            new Product { ProductName = "Chair", UnitsInStock = 15, UnitPrice = 50.00m, Category = "Furniture" }
////        };

////        while (true)
////        {
////            Console.WriteLine("\n=== Select an Operation ===");
////            Console.WriteLine("1. Get total units in stock per category");
////            Console.WriteLine("2. Get cheapest price per category");
////            Console.WriteLine("3. Get products with cheapest price per category (using Let)");
////            Console.WriteLine("4. Get most expensive price per category");
////            Console.WriteLine("5. Get products with most expensive price per category");
////            Console.WriteLine("6. Get average price per category");
////            Console.WriteLine("7. Exit");
////            Console.Write("Enter your choice (1-7): ");

////            string choice = Console.ReadLine();

////            if (choice == "7")
////            {
////                Console.WriteLine("Exiting. Thank you!");
////                break;
////            }

////            if (products == null || !products.Any())
////            {
////                Console.WriteLine("\nNo products available. Please ensure ListGenerators.ProductList is populated.");
////                continue;
////            }

////            switch (choice)
////            {
////                case "1":
////                    var totalUnitsPerCategory = products.GroupBy(p => p.Category)
////                        .Select(g => new { Category = g.Key, TotalUnits = g.Sum(p => p.UnitsInStock) });
////                    Console.WriteLine("\nTotal units in stock per category:");
////                    foreach (var item in totalUnitsPerCategory)
////                    {
////                        Console.WriteLine($"Category: {item.Category}, Total Units: {item.TotalUnits}");
////                    }
////                    break;

////                case "2":
////                    var cheapestPricePerCategory = products.GroupBy(p => p.Category)
////                        .Select(g => new { Category = g.Key, CheapestPrice = g.Min(p => p.UnitPrice) });
////                    Console.WriteLine("\nCheapest price per category:");
////                    foreach (var item in cheapestPricePerCategory)
////                    {
////                        Console.WriteLine($"Category: {item.Category}, Cheapest Price: {item.CheapestPrice}");
////                    }
////                    break;

////                case "3":
////                    var cheapestProductsPerCategory = from p in products
////                                                      group p by p.Category into g
////                                                      let cheapestPrice = g.Min(x => x.UnitPrice)
////                                                      select new { Category = g.Key, Products = g.Where(x => x.UnitPrice == cheapestPrice) };
////                    Console.WriteLine("\nProducts with cheapest price per category:");
////                    foreach (var item in cheapestProductsPerCategory)
////                    {
////                        Console.WriteLine($"Category: {item.Category}");
////                        foreach (var product in item.Products)
////                        {
////                            Console.WriteLine($"  Product: {product.ProductName}, Price: {product.UnitPrice}");
////                        }
////                    }
////                    break;

////                case "4":
////                    var mostExpensivePricePerCategory = products.GroupBy(p => p.Category)
////                        .Select(g => new { Category = g.Key, MostExpensivePrice = g.Max(p => p.UnitPrice) });
////                    Console.WriteLine("\nMost expensive price per category:");
////                    foreach (var item in mostExpensivePricePerCategory)
////                    {
////                        Console.WriteLine($"Category: {item.Category}, Most Expensive Price: {item.MostExpensivePrice}");
////                    }
////                    break;

////                case "5":
////                    var mostExpensiveProductsPerCategory = from p in products
////                                                           group p by p.Category into g
////                                                           let mostExpensivePrice = g.Max(x => x.UnitPrice)
////                                                           select new { Category = g.Key, Products = g.Where(x => x.UnitPrice == mostExpensivePrice) };
////                    Console.WriteLine("\nProducts with most expensive price per category:");
////                    foreach (var item in mostExpensiveProductsPerCategory)
////                    {
////                        Console.WriteLine($"Category: {item.Category}");
////                        foreach (var product in item.Products)
////                        {
////                            Console.WriteLine($"  Product: {product.ProductName}, Price: {product.UnitPrice}");
////                        }
////                    }
////                    break;

////                case "6":
////                    var averagePricePerCategory = products.GroupBy(p => p.Category)
////                        .Select(g => new { Category = g.Key, AveragePrice = g.Average(p => p.UnitPrice) });
////                    Console.WriteLine("\nAverage price per category:");
////                    foreach (var item in averagePricePerCategory)
////                    {
////                        Console.WriteLine($"Category: {item.Category}, Average Price: {item.AveragePrice:F2}");
////                    }
////                    break;

////                default:
////                    Console.WriteLine("\nInvalid choice, please try again!");
////                    break;
////            }
////        }
////    }
////}

////--------------------------------------------------------LINQ - Set Operators -------------------------------------------------------------

////using System;
////using System.Collections.Generic;
////using System.Linq;

////class Program
////{
////    static void Main()
////    {
////        // Sample data
////        var products = new List<Product>
////        {
////            new Product { Name = "Laptop", Category = "Electronics" },
////            new Product { Name = "Mouse", Category = "Electronics" },
////            new Product { Name = "Chair", Category = "Furniture" },
////            new Product { Name = "Desk", Category = "Furniture" },
////            new Product { Name = "Phone", Category = "Electronics" },
////            new Product { Name = "Table", Category = "Furniture" }
////        };

////        var customers = new List<Customer>
////        {
////            new Customer { Name = "Ahmed" },
////            new Customer { Name = "Mohamed" },
////            new Customer { Name = "Sara" },
////            new Customer { Name = "Laila" },
////            new Customer { Name = "Chris" }
////        };

////        while (true)
////        {
////            Console.Clear();
////            Console.WriteLine("=== LINQ Set Operators Menu ===");
////            Console.WriteLine("1. Find unique Category names from Products");
////            Console.WriteLine("2. Unique first letters from both products and customers");
////            Console.WriteLine("3. Common first letters from both products and customers");
////            Console.WriteLine("4. First letters of products NOT in customers");
////            Console.WriteLine("5. Last three characters from all names (with duplicates)");
////            Console.WriteLine("6. Display all products and customers");
////            Console.WriteLine("0. Exit");
////            Console.Write("Choose an option: ");

////            var choice = Console.ReadLine();

////            switch (choice)
////            {
////                case "1":
////                    ShowUniqueCategories(products);
////                    break;
////                case "2":
////                    ShowUniqueFirstLetters(products, customers);
////                    break;
////                case "3":
////                    ShowCommonFirstLetters(products, customers);
////                    break;
////                case "4":
////                    ShowProductOnlyFirstLetters(products, customers);
////                    break;
////                case "5":
////                    ShowLastThreeCharacters(products, customers);
////                    break;
////                case "6":
////                    DisplayAllData(products, customers);
////                    break;
////                case "0":
////                    return;
////                default:
////                    Console.WriteLine("Invalid choice! Press any key to continue...");
////                    Console.ReadKey();
////                    break;
////            }

////            if (choice != "0")
////            {
////                Console.WriteLine("\nPress any key to continue...");
////                Console.ReadKey();
////            }
////        }
////    }

////    static void ShowUniqueCategories(List<Product> products)
////    {
////        Console.WriteLine("\n--- Unique Categories ---");
////        var uniqueCategories = products.Select(p => p.Category).Distinct();

////        Console.WriteLine("Products:");
////        foreach (var product in products)
////        {
////            Console.WriteLine($"  - {product.Name} ({product.Category})");
////        }

////        Console.WriteLine("\nUnique Categories:");
////        foreach (var category in uniqueCategories)
////        {
////            Console.WriteLine($"  - {category}");
////        }
////    }

////    static void ShowUniqueFirstLetters(List<Product> products, List<Customer> customers)
////    {
////        Console.WriteLine("\n--- Unique First Letters ---");

////        var productFirstLetters = products.Select(p => p.Name[0]);
////        var customerFirstLetters = customers.Select(c => c.Name[0]);
////        var uniqueFirstLetters = productFirstLetters.Union(customerFirstLetters).Distinct().OrderBy(c => c);

////        Console.WriteLine("Product first letters: " + string.Join(", ", productFirstLetters.Distinct()));
////        Console.WriteLine("Customer first letters: " + string.Join(", ", customerFirstLetters.Distinct()));
////        Console.WriteLine("All unique first letters: " + string.Join(", ", uniqueFirstLetters));
////    }

////    static void ShowCommonFirstLetters(List<Product> products, List<Customer> customers)
////    {
////        Console.WriteLine("\n--- Common First Letters ---");

////        var productFirstLetters = products.Select(p => p.Name[0]);
////        var customerFirstLetters = customers.Select(c => c.Name[0]);
////        var commonFirstLetters = productFirstLetters.Intersect(customerFirstLetters).OrderBy(c => c);

////        Console.WriteLine("Product first letters: " + string.Join(", ", productFirstLetters.Distinct()));
////        Console.WriteLine("Customer first letters: " + string.Join(", ", customerFirstLetters.Distinct()));
////        Console.WriteLine("Common first letters: " + string.Join(", ", commonFirstLetters));
////    }

////    static void ShowProductOnlyFirstLetters(List<Product> products, List<Customer> customers)
////    {
////        Console.WriteLine("\n--- Product-only First Letters ---");

////        var productFirstLetters = products.Select(p => p.Name[0]);
////        var customerFirstLetters = customers.Select(c => c.Name[0]);
////        var productOnlyFirstLetters = productFirstLetters.Except(customerFirstLetters).OrderBy(c => c);

////        Console.WriteLine("Product first letters: " + string.Join(", ", productFirstLetters.Distinct()));
////        Console.WriteLine("Customer first letters: " + string.Join(", ", customerFirstLetters.Distinct()));
////        Console.WriteLine("Product-only first letters: " + string.Join(", ", productOnlyFirstLetters));
////    }

////    static void ShowLastThreeCharacters(List<Product> products, List<Customer> customers)
////    {
////        Console.WriteLine("\n--- Last Three Characters ---");

////        var productLastThree = products.Select(p =>
////            p.Name.Length >= 3 ? p.Name.Substring(p.Name.Length - 3) : p.Name);

////        var customerLastThree = customers.Select(c =>
////            c.Name.Length >= 3 ? c.Name.Substring(c.Name.Length - 3) : c.Name);

////        var allLastThreeChars = productLastThree.Concat(customerLastThree);

////        Console.WriteLine("Products last 3 chars:");
////        foreach (var product in products)
////        {
////            var lastThree = product.Name.Length >= 3 ?
////                product.Name.Substring(product.Name.Length - 3) : product.Name;
////            Console.WriteLine($"  - {product.Name} -> {lastThree}");
////        }

////        Console.WriteLine("\nCustomers last 3 chars:");
////        foreach (var customer in customers)
////        {
////            var lastThree = customer.Name.Length >= 3 ?
////                customer.Name.Substring(customer.Name.Length - 3) : customer.Name;
////            Console.WriteLine($"  - {customer.Name} -> {lastThree}");
////        }

////        Console.WriteLine("\nAll last three characters: " + string.Join(", ", allLastThreeChars));
////    }

////    static void DisplayAllData(List<Product> products, List<Customer> customers)
////    {
////        Console.WriteLine("\n--- All Products ---");
////        foreach (var product in products)
////        {
////            Console.WriteLine($"  - {product.Name} ({product.Category})");
////        }

////        Console.WriteLine("\n--- All Customers ---");
////        foreach (var customer in customers)
////        {
////            Console.WriteLine($"  - {customer.Name}");
////        }
////    }
////}

////class Product
////{
////    public string Name { get; set; }
////    public string Category { get; set; }
////}

////class Customer
////{
////    public string Name { get; set; }
////}


////--------------------------------------------------------LINQ - Partitioning Operators -------------------------------------------------------------

////using System;
////using System.Collections.Generic;
////using System.Linq;

////class Program
////{
////    static void Main()
////    {

////        var customers = new List<Customer>
////        {
////            new Customer { Name = "Ahmed", City = "Cairo", Orders = new List<Order>
////            {
////                new Order { OrderID = 1, Product = "Laptop", Amount = 1000 },
////                new Order { OrderID = 2, Product = "Mouse", Amount = 50 },
////                new Order { OrderID = 3, Product = "Keyboard", Amount = 80 }
////            }},
////            new Customer { Name = "Mohamed", City = "Washington", Orders = new List<Order>
////            {
////                new Order { OrderID = 4, Product = "Phone", Amount = 500 },
////                new Order { OrderID = 5, Product = "Tablet", Amount = 300 },
////                new Order { OrderID = 6, Product = "Headphones", Amount = 100 },
////                new Order { OrderID = 7, Product = "Charger", Amount = 25 },
////                new Order { OrderID = 8, Product = "Case", Amount = 15 }
////            }},
////            new Customer { Name = "Sara", City = "Washington", Orders = new List<Order>
////            {
////                new Order { OrderID = 9, Product = "Book", Amount = 20 },
////                new Order { OrderID = 10, Product = "Pen", Amount = 5 },
////                new Order { OrderID = 11, Product = "Notebook", Amount = 10 }
////            }},
////            new Customer { Name = "Laila", City = "Alexandria", Orders = new List<Order>
////            {
////                new Order { OrderID = 12, Product = "Chair", Amount = 150 },
////                new Order { OrderID = 13, Product = "Desk", Amount = 200 }
////            }}
////        };

////        int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

////        while (true)
////        {
////            Console.Clear();
////            Console.WriteLine("=== LINQ Partitioning Operators Menu ===");
////            Console.WriteLine("1. First 3 orders from Washington customers");
////            Console.WriteLine("2. All but first 2 orders from Washington customers");
////            Console.WriteLine("3. Elements until number < position");
////            Console.WriteLine("4. Elements starting from first divisible by 3");
////            Console.WriteLine("5. Elements starting from first number < position");
////            Console.WriteLine("6. Display all customers and orders");
////            Console.WriteLine("7. Display numbers array");
////            Console.WriteLine("0. Exit");
////            Console.Write("Choose an option: ");

////            var choice = Console.ReadLine();

////            switch (choice)
////            {
////                case "1":
////                    FirstThreeWashingtonOrders(customers);
////                    break;
////                case "2":
////                    AllButFirstTwoWashingtonOrders(customers);
////                    break;
////                case "3":
////                    UntilNumberLessThanPosition(numbers);
////                    break;
////                case "4":
////                    StartingFromDivisibleByThree(numbers);
////                    break;
////                case "5":
////                    StartingFromNumberLessThanPosition(numbers);
////                    break;
////                case "6":
////                    DisplayAllCustomers(customers);
////                    break;
////                case "7":
////                    DisplayNumbersArray(numbers);
////                    break;
////                case "0":
////                    return;
////                default:
////                    Console.WriteLine("Invalid choice! Press any key to continue...");
////                    Console.ReadKey();
////                    break;
////            }

////            if (choice != "0")
////            {
////                Console.WriteLine("\nPress any key to continue...");
////                Console.ReadKey();
////            }
////        }
////    }

////    static void FirstThreeWashingtonOrders(List<Customer> customers)
////    {
////        Console.WriteLine("\n--- First 3 Orders from Washington Customers ---");

////        var washingtonOrders = customers
////            .Where(c => c.City == "Washington")
////            .SelectMany(c => c.Orders)
////            .Take(3);

////        Console.WriteLine("Washington Customers:");
////        var washingtonCustomers = customers.Where(c => c.City == "Washington");
////        foreach (var customer in washingtonCustomers)
////        {
////            Console.WriteLine($"  {customer.Name}: {customer.Orders.Count} orders");
////        }

////        Console.WriteLine("\nFirst 3 Orders:");
////        foreach (var order in washingtonOrders)
////        {
////            Console.WriteLine($"  OrderID: {order.OrderID}, Product: {order.Product}, Amount: ${order.Amount}");
////        }
////    }

////    static void AllButFirstTwoWashingtonOrders(List<Customer> customers)
////    {
////        Console.WriteLine("\n--- All But First 2 Orders from Washington Customers ---");

////        var washingtonOrders = customers
////            .Where(c => c.City == "Washington")
////            .SelectMany(c => c.Orders)
////            .Skip(2);

////        Console.WriteLine("All Washington Orders:");
////        var allWashingtonOrders = customers
////            .Where(c => c.City == "Washington")
////            .SelectMany(c => c.Orders);

////        foreach (var order in allWashingtonOrders)
////        {
////            Console.WriteLine($"  OrderID: {order.OrderID}, Product: {order.Product}, Amount: ${order.Amount}");
////        }

////        Console.WriteLine("\nAfter Skipping First 2 Orders:");
////        foreach (var order in washingtonOrders)
////        {
////            Console.WriteLine($"  OrderID: {order.OrderID}, Product: {order.Product}, Amount: ${order.Amount}");
////        }
////    }

////    static void UntilNumberLessThanPosition(int[] numbers)
////    {
////        Console.WriteLine("\n--- Elements Until Number < Position ---");
////        Console.WriteLine("Numbers: " + string.Join(", ", numbers));
////        Console.WriteLine("Positions: 0, 1, 2, 3, 4, 5, 6, 7, 8, 9");

////        var result = numbers.TakeWhile((n, index) => n >= index);

////        Console.WriteLine("\nCondition: Take numbers while number >= position");
////        Console.WriteLine("Result: " + string.Join(", ", result));

////        Console.WriteLine("\nStep by step:");
////        for (int i = 0; i < numbers.Length; i++)
////        {
////            bool condition = numbers[i] >= i;
////            Console.WriteLine($"  numbers[{i}] = {numbers[i]}, position = {i}, {numbers[i]} >= {i} = {condition}");
////            if (!condition) break;
////        }
////    }

////    static void StartingFromDivisibleByThree(int[] numbers)
////    {
////        Console.WriteLine("\n--- Elements Starting from First Divisible by 3 ---");
////        Console.WriteLine("Numbers: " + string.Join(", ", numbers));

////        var result = numbers.SkipWhile(n => n % 3 != 0);

////        Console.WriteLine("\nCondition: Skip numbers until we find one divisible by 3");
////        Console.WriteLine("Result: " + string.Join(", ", result));

////        Console.WriteLine("\nStep by step:");
////        bool found = false;
////        foreach (var n in numbers)
////        {
////            if (!found && n % 3 == 0)
////            {
////                Console.WriteLine($"  {n} is divisible by 3 ✓ - START TAKING");
////                found = true;
////            }

////            if (found)
////            {
////                Console.WriteLine($"  Taking: {n}");
////            }
////            else
////            {
////                Console.WriteLine($"  Skipping: {n} (not divisible by 3)");
////            }
////        }
////    }

////    static void StartingFromNumberLessThanPosition(int[] numbers)
////    {
////        Console.WriteLine("\n--- Elements Starting from First Number < Position ---");
////        Console.WriteLine("Numbers: " + string.Join(", ", numbers));
////        Console.WriteLine("Positions: 0, 1, 2, 3, 4, 5, 6, 7, 8, 9");

////        var result = numbers.SkipWhile((n, index) => n >= index);

////        Console.WriteLine("\nCondition: Skip numbers while number >= position");
////        Console.WriteLine("Result: " + string.Join(", ", result));

////        Console.WriteLine("\nStep by step:");
////        bool startedTaking = false;
////        for (int i = 0; i < numbers.Length; i++)
////        {
////            if (!startedTaking && numbers[i] < i)
////            {
////                Console.WriteLine($"  numbers[{i}] = {numbers[i]}, position = {i}, {numbers[i]} < {i} = true ✓ - START TAKING");
////                startedTaking = true;
////            }

////            if (startedTaking)
////            {
////                Console.WriteLine($"  Taking: {numbers[i]} (position {i})");
////            }
////            else
////            {
////                Console.WriteLine($"  Skipping: {numbers[i]} (position {i}) - {numbers[i]} >= {i}");
////            }
////        }
////    }

////    static void DisplayAllCustomers(List<Customer> customers)
////    {
////        Console.WriteLine("\n--- All Customers and Orders ---");
////        foreach (var customer in customers)
////        {
////            Console.WriteLine($"\n{customer.Name} ({customer.City}):");
////            foreach (var order in customer.Orders)
////            {
////                Console.WriteLine($"  Order {order.OrderID}: {order.Product} - ${order.Amount}");
////            }
////        }
////    }

////    static void DisplayNumbersArray(int[] numbers)
////    {
////        Console.WriteLine("\n--- Numbers Array ---");
////        Console.WriteLine("Values: " + string.Join(", ", numbers));
////        Console.WriteLine("\nWith positions:");
////        for (int i = 0; i < numbers.Length; i++)
////        {
////            Console.WriteLine($"  Index {i}: {numbers[i]}");
////        }
////    }
////}

////class Customer
////{
////    public string Name { get; set; }
////    public string City { get; set; }
////    public List<Order> Orders { get; set; }
////}

////class Order
////{
////    public int OrderID { get; set; }
////    public string Product { get; set; }
////    public decimal Amount { get; set; }
////}

////--------------------------------------------------------LINQ - Quantifiers -------------------------------------------------------------
////using System;
////using System.Collections.Generic;
////using System.Linq;
////using System.IO;

////class Program
////{
////    static void Main()
////    {
////        // Sample data for products
////        var products = new List<Product>
////        {
////            new Product { Name = "Laptop", Category = "Electronics", InStock = true },
////            new Product { Name = "Mouse", Category = "Electronics", InStock = false },
////            new Product { Name = "Keyboard", Category = "Electronics", InStock = true },
////            new Product { Name = "Phone", Category = "Electronics", InStock = true },
////            new Product { Name = "Chair", Category = "Furniture", InStock = true },
////            new Product { Name = "Desk", Category = "Furniture", InStock = true },
////            new Product { Name = "Bookshelf", Category = "Furniture", InStock = false },
////            new Product { Name = "Table", Category = "Furniture", InStock = true },
////            new Product { Name = "Pen", Category = "Stationery", InStock = true },
////            new Product { Name = "Notebook", Category = "Stationery", InStock = true },
////            new Product { Name = "Stapler", Category = "Stationery", InStock = true }
////        };

////        while (true)
////        {
////            Console.Clear();
////            Console.WriteLine("=== LINQ Quantifiers Menu ===");
////            Console.WriteLine("1. Check if any words contain 'ei' (from dictionary)");
////            Console.WriteLine("2. Products grouped by category (at least one out of stock)");
////            Console.WriteLine("3. Products grouped by category (all in stock)");
////            Console.WriteLine("4. Display all products");
////            Console.WriteLine("5. Create sample dictionary file");
////            Console.WriteLine("0. Exit");
////            Console.Write("Choose an option: ");

////            var choice = Console.ReadLine();

////            switch (choice)
////            {
////                case "1":
////                    CheckForEiSubstring();
////                    break;
////                case "2":
////                    CategoriesWithOutOfStockProducts(products);
////                    break;
////                case "3":
////                    CategoriesWithAllInStock(products);
////                    break;
////                case "4":
////                    DisplayAllProducts(products);
////                    break;
////                case "5":
////                    CreateSampleDictionary();
////                    break;
////                case "0":
////                    return;
////                default:
////                    Console.WriteLine("Invalid choice! Press any key to continue...");
////                    Console.ReadKey();
////                    break;
////            }

////            if (choice != "0")
////            {
////                Console.WriteLine("\nPress any key to continue...");
////                Console.ReadKey();
////            }
////        }
////    }

////    static void CheckForEiSubstring()
////    {
////        Console.WriteLine("\n--- Check if any words contain 'ei' ---");

////        try
////        {
////            // Check if dictionary file exists
////            if (!File.Exists("dictionary_english.txt"))
////            {
////                Console.WriteLine("Dictionary file not found. Please create sample dictionary first (option 5).");
////                return;
////            }

////            // Read all words from dictionary
////            string[] words = File.ReadAllLines("dictionary_english.txt");
////            Console.WriteLine($"Total words in dictionary: {words.Length}");

////            // Check if ANY words contain 'ei'
////            bool anyContainsEi = words.Any(word => word.Contains("ei"));

////            // Find words that contain 'ei'
////            var wordsWithEi = words.Where(word => word.Contains("ei")).ToArray();

////            Console.WriteLine($"\nAny words contain 'ei': {anyContainsEi}");
////            Console.WriteLine($"Number of words containing 'ei': {wordsWithEi.Length}");

////            if (wordsWithEi.Length > 0)
////            {
////                Console.WriteLine("\nFirst 10 words containing 'ei':");
////                foreach (var word in wordsWithEi.Take(10))
////                {
////                    Console.WriteLine($"  - {word}");
////                }

////                if (wordsWithEi.Length > 10)
////                {
////                    Console.WriteLine($"  ... and {wordsWithEi.Length - 10} more");
////                }
////            }

////            // Additional analysis
////            Console.WriteLine($"\n--- Analysis ---");
////            Console.WriteLine($"Total words: {words.Length}");
////            Console.WriteLine($"Words with 'ei': {wordsWithEi.Length}");
////            Console.WriteLine($"Percentage: {(double)wordsWithEi.Length / words.Length * 100:F2}%");
////        }
////        catch (Exception ex)
////        {
////            Console.WriteLine($"Error reading dictionary file: {ex.Message}");
////        }
////    }

////    static void CategoriesWithOutOfStockProducts(List<Product> products)
////    {
////        Console.WriteLine("\n--- Categories with AT LEAST ONE Out-of-Stock Product ---");

////        // Group products by category and filter categories that have any out-of-stock product
////        var categoriesWithOutOfStock = products
////            .GroupBy(p => p.Category)
////            .Where(g => g.Any(p => !p.InStock))  // Quantifier: ANY product not in stock
////            .Select(g => new
////            {
////                Category = g.Key,
////                Products = g.ToList(),
////                OutOfStockCount = g.Count(p => !p.InStock),
////                TotalProducts = g.Count()
////            });

////        Console.WriteLine("Categories with at least one out-of-stock product:");

////        if (!categoriesWithOutOfStock.Any())
////        {
////            Console.WriteLine("  No categories have out-of-stock products.");
////            return;
////        }

////        foreach (var category in categoriesWithOutOfStock)
////        {
////            Console.WriteLine($"\n{category.Category}:");
////            Console.WriteLine($"  Total Products: {category.TotalProducts}");
////            Console.WriteLine($"  Out of Stock: {category.OutOfStockCount}");
////            Console.WriteLine($"  Products:");

////            foreach (var product in category.Products)
////            {
////                string stockStatus = product.InStock ? "In Stock" : "OUT OF STOCK";
////                Console.WriteLine($"    - {product.Name} ({stockStatus})");
////            }
////        }

////        // Summary
////        Console.WriteLine($"\n--- Summary ---");
////        Console.WriteLine($"Total categories: {products.Select(p => p.Category).Distinct().Count()}");
////        Console.WriteLine($"Categories with out-of-stock products: {categoriesWithOutOfStock.Count()}");
////    }

////    static void CategoriesWithAllInStock(List<Product> products)
////    {
////        Console.WriteLine("\n--- Categories with ALL Products In Stock ---");

////        // Group products by category and filter categories where ALL products are in stock
////        var categoriesAllInStock = products
////            .GroupBy(p => p.Category)
////            .Where(g => g.All(p => p.InStock))  // Quantifier: ALL products in stock
////            .Select(g => new
////            {
////                Category = g.Key,
////                Products = g.ToList(),
////                TotalProducts = g.Count()
////            });

////        Console.WriteLine("Categories where ALL products are in stock:");

////        if (!categoriesAllInStock.Any())
////        {
////            Console.WriteLine("  No categories have all products in stock.");
////            return;
////        }

////        foreach (var category in categoriesAllInStock)
////        {
////            Console.WriteLine($"\n{category.Category}:");
////            Console.WriteLine($"  Total Products: {category.TotalProducts}");
////            Console.WriteLine($"  All products are IN STOCK ✓");
////            Console.WriteLine($"  Products:");

////            foreach (var product in category.Products)
////            {
////                Console.WriteLine($"    - {product.Name}");
////            }
////        }


////        Console.WriteLine($"\n--- Summary ---");
////        Console.WriteLine($"Total categories: {products.Select(p => p.Category).Distinct().Count()}");
////        Console.WriteLine($"Categories with all products in stock: {categoriesAllInStock.Count()}");
////    }

////    static void DisplayAllProducts(List<Product> products)
////    {
////        Console.WriteLine("\n--- All Products ---");

////        var groupedProducts = products.GroupBy(p => p.Category);

////        foreach (var group in groupedProducts)
////        {
////            Console.WriteLine($"\n{group.Key}:");
////            foreach (var product in group)
////            {
////                string stockStatus = product.InStock ? "In Stock" : "OUT OF STOCK";
////                Console.WriteLine($"  - {product.Name} ({stockStatus})");
////            }
////        }

////        Console.WriteLine($"\n--- Inventory Summary ---");
////        Console.WriteLine($"Total Products: {products.Count}");
////        Console.WriteLine($"In Stock: {products.Count(p => p.InStock)}");
////        Console.WriteLine($"Out of Stock: {products.Count(p => !p.InStock)}");
////        Console.WriteLine($"Categories: {products.Select(p => p.Category).Distinct().Count()}");
////    }

////    static void CreateSampleDictionary()
////    {
////        Console.WriteLine("\n--- Creating Sample Dictionary File ---");

////        try
////        {
////            // Sample English words including some with 'ei'
////            string[] sampleWords = {
////                "apple", "banana", "cherry", "date", "elderberry",
////                "fig", "grape", "honey", "ice", "juice",
////                "king", "lemon", "mango", "nut", "orange",
////                "peach", "quince", "raspberry", "strawberry", "tangerine",
////                "unique", "vanilla", "watermelon", "xigua", "yellow",
////                "zucchini", "receive", "ceiling", "deceive", "perceive",
////                "conceive", "receipt", "seize", "weird", "either",
////                "neither", "leisure", "protein", "caffeine", "codeine"
////            };

////            File.WriteAllLines("dictionary_english.txt", sampleWords);
////            Console.WriteLine("Sample dictionary file created successfully!");
////            Console.WriteLine($"Total words: {sampleWords.Length}");
////            Console.WriteLine("File name: dictionary_english.txt");

////            // Show words with 'ei'
////            var wordsWithEi = sampleWords.Where(word => word.Contains("ei")).ToArray();
////            Console.WriteLine($"\nWords with 'ei' in sample dictionary:");
////            foreach (var word in wordsWithEi)
////            {
////                Console.WriteLine($"  - {word}");
////            }
////        }
////        catch (Exception ex)
////        {
////            Console.WriteLine($"Error creating dictionary file: {ex.Message}");
////        }
////    }
////}

////class Product
////{
////    public string Name { get; set; }
////    public string Category { get; set; }
////    public bool InStock { get; set; }
////}

////--------------------------------------------------------LINQ – Grouping Operators-------------------------------------------------------------


//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.IO;

//class Program
//{
//    static void Main()
//    {
//        while (true)
//        {
//            Console.Clear();
//            Console.WriteLine("=== LINQ Grouping Operators Menu ===");
//            Console.WriteLine("1. Group numbers by remainder when divided by 5");
//            Console.WriteLine("2. Group words by first letter (from dictionary)");
//            Console.WriteLine("3. Group words by same characters (anagrams)");
//            Console.WriteLine("4. Create sample dictionary file");
//            Console.WriteLine("0. Exit");
//            Console.Write("Choose an option: ");

//            var choice = Console.ReadLine();

//            switch (choice)
//            {
//                case "1":
//                    GroupNumbersByRemainder();
//                    break;
//                case "2":
//                    GroupWordsByFirstLetter();
//                    break;
//                case "3":
//                    GroupWordsBySameCharacters();
//                    break;
//                case "4":
//                    CreateSampleDictionary();
//                    break;
//                case "0":
//                    return;
//                default:
//                    Console.WriteLine("Invalid choice! Press any key to continue...");
//                    Console.ReadKey();
//                    break;
//            }

//            if (choice != "0")
//            {
//                Console.WriteLine("\nPress any key to continue...");
//                Console.ReadKey();
//            }
//        }
//    }

//    static void GroupNumbersByRemainder()
//    {
//        Console.WriteLine("\n--- Group Numbers by Remainder when divided by 5 ---");

//        List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

//        Console.WriteLine("Numbers: " + string.Join(", ", numbers));
//        Console.WriteLine("\nGrouping by remainder when divided by 5:\n");

//        var groupedNumbers = numbers.GroupBy(n => n % 5).OrderBy(g => g.Key);

//        foreach (var group in groupedNumbers)
//        {
//            Console.WriteLine($"Remainder {group.Key}: {string.Join(", ", group.OrderBy(n => n))}");
//        }

//        // Additional analysis
//        Console.WriteLine($"\n--- Analysis ---");
//        foreach (var group in groupedNumbers)
//        {
//            Console.WriteLine($"Remainder {group.Key}: {group.Count()} numbers, Sum: {group.Sum()}, Average: {group.Average():F2}");
//        }
//    }

//    static void GroupWordsByFirstLetter()
//    {
//        Console.WriteLine("\n--- Group Words by First Letter ---");

//        try
//        {
//            if (!File.Exists("dictionary_english.txt"))
//            {
//                Console.WriteLine("Dictionary file not found. Please create sample dictionary first (option 4).");
//                return;
//            }

//            string[] words = File.ReadAllLines("dictionary_english.txt");
//            Console.WriteLine($"Total words in dictionary: {words.Length}");

//            // Group words by first letter
//            var groupedWords = words
//                .Where(word => !string.IsNullOrEmpty(word))
//                .GroupBy(word => char.ToUpper(word[0]))  // Group by first letter (case insensitive)
//                .OrderBy(g => g.Key);

//            Console.WriteLine("\nWords grouped by first letter:\n");

//            foreach (var group in groupedWords)
//            {
//                Console.WriteLine($"'{group.Key}': {group.Count()} words");
//                Console.WriteLine($"   Examples: {string.Join(", ", group.Take(5))}");
//                if (group.Count() > 5)
//                {
//                    Console.WriteLine($"   ... and {group.Count() - 5} more");
//                }
//                Console.WriteLine();
//            }

//            // Summary
//            Console.WriteLine("--- Summary ---");
//            Console.WriteLine($"Total letters used: {groupedWords.Count()}");
//            Console.WriteLine($"Letter with most words: '{groupedWords.OrderByDescending(g => g.Count()).First().Key}'");
//            Console.WriteLine($"Letter with fewest words: '{groupedWords.OrderBy(g => g.Count()).First().Key}'");
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Error: {ex.Message}");
//        }
//    }

//    static void GroupWordsBySameCharacters()
//    {
//        Console.WriteLine("\n--- Group Words by Same Characters (Anagrams) ---");

//        string[] Arr = { "from", "salt", "earn", "last", "near", "form" };

//        Console.WriteLine("Input words: " + string.Join(", ", Arr));
//        Console.WriteLine("\nGrouping words that are anagrams (same characters):\n");

//        // Custom comparer for anagrams
//        var groupedAnagrams = Arr.GroupBy(
//            word => new string(word.OrderBy(c => c).ToArray()),  // Key: sorted characters
//            new AnagramEqualityComparer()
//        );

//        foreach (var group in groupedAnagrams)
//        {
//            Console.WriteLine($"Anagram Group '{string.Join("", group.Key.OrderBy(c => c))}': {string.Join(", ", group)}");

//            // Show the sorted characters that make the key
//            Console.WriteLine($"   Characters: {string.Join("", group.Key.OrderBy(c => c))}");
//            Console.WriteLine($"   Count: {group.Count()} words");
//            Console.WriteLine();
//        }

//        // Additional analysis with more examples
//        Console.WriteLine("--- Detailed Analysis ---");
//        foreach (var group in groupedAnagrams)
//        {
//            Console.WriteLine($"Group Key: {new string(group.Key.OrderBy(c => c).ToArray())}");
//            foreach (var word in group)
//            {
//                var sortedChars = new string(word.OrderBy(c => c).ToArray());
//                Console.WriteLine($"   {word} -> sorted: {sortedChars}");
//            }
//            Console.WriteLine();
//        }
//    }

//    static void CreateSampleDictionary()
//    {
//        Console.WriteLine("\n--- Creating Sample Dictionary File ---");

//        try
//        {
//            string[] sampleWords = {
//                "apple", "banana", "cherry", "date", "elderberry",
//                "fig", "grape", "honey", "ice", "juice",
//                "king", "lemon", "mango", "nut", "orange",
//                "peach", "quince", "raspberry", "strawberry", "tangerine",
//                "unique", "vanilla", "watermelon", "xylophone", "yellow",
//                "zucchini", "ant", "bear", "cat", "dog",
//                "elephant", "fox", "goat", "horse", "iguana",
//                "jaguar", "kangaroo", "lion", "monkey", "newt",
//                "octopus", "penguin", "quail", "rabbit", "snake",
//                "tiger", "urchin", "vulture", "whale", "yak",
//                "from", "form", "salt", "last", "earn",
//                "near", "heart", "earth", "listen", "silent"
//            };

//            File.WriteAllLines("dictionary_english.txt", sampleWords);
//            Console.WriteLine("Sample dictionary file created successfully!");
//            Console.WriteLine($"Total words: {sampleWords.Length}");
//            Console.WriteLine("File name: dictionary_english.txt");

//            // Show some statistics
//            var firstLetterGroups = sampleWords.GroupBy(word => char.ToUpper(word[0])).OrderBy(g => g.Key);
//            Console.WriteLine("\nFirst letter distribution in sample:");
//            foreach (var group in firstLetterGroups.Take(10)) // Show first 10 letters
//            {
//                Console.WriteLine($"  {group.Key}: {group.Count()} words");
//            }
//        }
//        catch (Exception ex)
//        {
//            Console.WriteLine($"Error creating dictionary file: {ex.Message}");
//        }
//    }
//}

//// Custom equality comparer for anagrams
//public class AnagramEqualityComparer : IEqualityComparer<string>
//{
//    public bool Equals(string x, string y)
//    {
//        if (x == null && y == null) return true;
//        if (x == null || y == null) return false;

//        // Two words are equal if they have the same characters (case insensitive)
//        return x.ToLower().OrderBy(c => c).SequenceEqual(y.ToLower().OrderBy(c => c));
//    }

//    public int GetHashCode(string obj)
//    {
//        if (obj == null) return 0;

//        // Hash code based on sorted characters (case insensitive)
//        return new string(obj.ToLower().OrderBy(c => c).ToArray()).GetHashCode();
//    }
//}