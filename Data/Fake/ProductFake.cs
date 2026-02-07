using Bogus;
using E_commerce.Models;
using System.Collections.Generic;

namespace E_commerce.Data.Fake
{
    public static class ProductFake
    {
        public static List<Product> Generate(List<Category> categories, int count = 50)
        {
            var faker = new Faker<Product>("vi")
                .RuleFor(p => p.Name, f =>
                {
                    var name = f.Commerce.ProductName();
                    return name.Length > 100 ? name.Substring(0, 100) : name;
                })
                .RuleFor(p => p.Price, f =>
                {
                    // Giá tiền Việt, làm tròn nghìn
                    var price = f.Random.Double(50_000, 20_000_000);
                    return Math.Round(price / 1000) * 1000;
                })
                .RuleFor(p => p.Description, f =>
                {
                    var desc = f.Lorem.Paragraph();
                    return desc.Length > 500 ? desc.Substring(0, 500) : desc;
                })
                .RuleFor(p => p.ImageUrl, f =>
                    $"https://picsum.photos/seed/{f.Random.Guid()}/600/600"
                )
                .RuleFor(p => p.CategoryId, f =>
                    f.PickRandom(categories).Id
                );

            return faker.Generate(count);
        }
    }
}
