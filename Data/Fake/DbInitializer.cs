namespace E_commerce.Data.Fake
{
    public class DbInitializer
    {
        public static void Seed(IServiceProvider services)
        {
            var context = services.GetRequiredService<AppDbContext>();

            // Seed Categories
            if (!context.Categories.Any())
            {
                var categories = CategoryFake.Generate(8);
                context.Categories.AddRange(categories);
                context.SaveChanges();
            }

            // LẤY CATEGORY TỪ DB (CỰC KỲ QUAN TRỌNG)
            var categoriesInDb = context.Categories.ToList();

            // Seed Products
            if (!context.Products.Any())
            {
                var products = ProductFake.Generate(categoriesInDb, 100);
                context.Products.AddRange(products);
                context.SaveChanges();
            }

        }
    }
}
