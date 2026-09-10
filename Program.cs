namespace LINQ_ICE_2_Products
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            //How to format in visual studiio? control k doesnt work
            List<Product> products = new List<Product>
            {
                new Product(1, "Milk", 1.99m, 10, "Dairy"),
                new Product(2, "Eggs", 2.99m, 10, "Dairy"),
                new Product(3, "Cereal", 3.99m, 10, "Dairy"),
                new Product(4, "Cheese", 4.99m, 10, "Dairy"),
                new Product(5, "Butter", 5.99m, 10, "Dairy"),
                new Product(6, "Apples", 6.99m, 10, "Produce"),
                new Product(7, "Oranges", 7.99m, 10, "Produce"),
                new Product(8, "Bananas", 8.99m, 10, "Produce"),
                new Product(9, "Broccoli", 9.99m, 10, "Produce"),
                new Product(10, "Carrots", 10.99m, 10, "Produce"),
                new Product(11 , "Laptops", 1100.99m, 5, "Electronics"),
                new Product(12, "Desktops", 1289.99m, 10, "Electronics"),
                new Product(13, "Monitors", 130.99m, 10, "Electronics"),
                new Product(14, "Keyboards", 184.99m, 10, "Electronics"),
                new Product(14, "Keyboards", 149.99m, 10, "Electronics"),
                new Product(15, "Mouses", 156.99m, 9, "Electronics"),
                new Product(16, "Headphones", 89.99m, 10, "Electronics"),
                new Product(17, "Speakers", 213.99m, 2, "Electronics"),
                new Product(18, "Tablets", 513.99m, 10, "Electronics"),
                new Product(19, "Printers", 780.99m, 0, "Electronics"),
                new Product(20 , "Tables", 900.99m, 10, "Furniture"),
                new Product(21, "Chairs", 211.99m, 10, "Furniture"),
                new Product(22, "Couches", 2243.99m, 10, "Furniture"),
                new Product(23, "Sofas", 23.99m, 10, "Furniture"),
                new Product(24, "Dining Tables", 2423.99m, 7, "Furniture"),
                new Product(25, "Bed Frames", 2532.99m, 1, "Furniture")
};
            // Queary to find all products in the electronics category
            //var is determined by vs
            var electronicsProducts = from product in products
                                      where product.Category == "Electronics"
                                      select product;
            Console.WriteLine("Products in Electronics Category:");
            foreach (var product in electronicsProducts)
            {
                Console.WriteLine($"{product.Name} - {product.Price:C}");
            }

            // Query to find prices grater than 100
            var expensiveProducts = from p in products
                                    where p.Price > 100m
                                    select new { p.Name, p.Price };
            Console.WriteLine("\nProducts with Price greater than R100:");
            foreach (var product in expensiveProducts)
            {
                Console.WriteLine($"{product.Name} - {product.Price:C}");
            }

            // Query price acending
            var orderedProducts = from a in products
                                  orderby a.Price ascending
                                  select a;
            Console.WriteLine("\nProducts Ordered by Price (Ascending):");
            foreach (var product in orderedProducts)
            {
                Console.WriteLine($"{product.Name} - {product.Price:C}");
            }

            // Query category count
            var groupedProducts = from anything in products
                                  group anything by anything.Category into g
                                  select new { Category = g.Key, Count = g.Count() };
            Console.WriteLine("\nProduct Count by Category:");
            foreach (var group in groupedProducts)
            {
                Console.WriteLine($"{group.Category}: {group.Count}");
            }

            // Query avg price
            var averagePrice = products.Average(p => p.Price);
            Console.WriteLine($"\nAverage Price of All Products: {averagePrice:C}");

            // Query most expensive
            var mostExpensiveProduct = products.OrderByDescending(p => p.Price).FirstOrDefault();
            Console.WriteLine($"\nMost Expensive Product: {mostExpensiveProduct.Name} - {mostExpensiveProduct.Price:C}");

            // Query determine if there is low stock
            var lowStockProducts = products.Any(p => p.Stock < 10);
            Console.WriteLine($"\nAre there any products with stock less than 10? {(lowStockProducts ? "Yes" : "No")}");
        }
    }
}