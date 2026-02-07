using Bogus;
using E_commerce.Models;

namespace E_commerce.Data.Fake
{
    public static class CategoryFake
    {
     public static List<Category> Generate(int count = 8)
        {
  var faker = new Faker<Category>("vi")
.RuleFor(c => c.Name, f =>
                {
   var categoryType = f.PickRandom(
         "Điện tử",
         "Thời trang",
      "Gia dụng",
           "Thể thao",
      "Sách",
         "Đồ chơi",
            "Làm đẹp",
     "Thực phẩm"
  );
          var subcategory = f.Commerce.Categories(1)[0];
      var name = $"{categoryType} - {subcategory}";
          return name.Length > 50 ? name.Substring(0, 50) : name;
                })
      .RuleFor(c => c.Description, f =>
          f.Lorem.Sentence(10, 20) // Mô tả từ 10-20 từ
                );

        return faker.Generate(count);
    }

        // Tạo category với department từ Bogus Commerce
   public static List<Category> GenerateWithDepartment(int count = 8)
 {
        var faker = new Faker<Category>("vi")
       .RuleFor(c => c.Name, f =>
  {
       var name = f.Commerce.Department();
          return name.Length > 50 ? name.Substring(0, 50) : name;
                })
 .RuleFor(c => c.Description, f =>
    $"{f.Commerce.ProductDescription()} {f.Lorem.Sentence()}"
        );

      return faker.Generate(count);
    }

        // Tạo category với tên ngẫu nhiên từ danh sách có sẵn
        public static List<Category> GenerateFromList(int count = 8)
        {
      var categoryNames = new[]
            {
       "Điện thoại & Phụ kiện",
         "Laptop & Máy tính",
    "TV & Thiết bị nghe nhìn",
         "Máy ảnh & Quay phim",
    "Đồng hồ thông minh",
      "Tai nghe & Loa",
                "Phụ kiện điện tử",
     "Gaming & Console",
    "Nhà cửa & Đời sống",
      "Thời trang Nam",
     "Thời trang Nữ",
        "Giày dép",
        "Túi xách & Balo",
  "Đồng hồ",
       "Trang sức",
         "Sức khỏe & Làm đẹp",
                "Thể thao & Du lịch",
                "Ô tô & Xe máy",
      "Sách & Văn phòng phẩm",
     "Đồ chơi & Mẹ bé"
  };

    var faker = new Faker<Category>("vi")
  .RuleFor(c => c.Name, f => f.PickRandom(categoryNames))
    .RuleFor(c => c.Description, f =>
      string.Join(" ", f.Lorem.Sentences(f.Random.Int(2, 4))) // 2-4 câu mô tả
        );

   return faker.Generate(count);
}

      // Tạo category với cấu trúc chi tiết hơn
  public static List<Category> GenerateDetailed(int count = 8)
        {
            var faker = new Faker<Category>("vi")
       .RuleFor(c => c.Name, f =>
      {
              var adjective = f.Commerce.ProductAdjective();
           var material = f.Commerce.ProductMaterial();
        var category = f.Commerce.Categories(1)[0];
         var name = $"{adjective} {material} {category}";
    return name.Length > 50 ? name.Substring(0, 50) : name;
     })
         .RuleFor(c => c.Description, (f, c) =>
                    $"Danh mục {c.Name} bao gồm {f.Commerce.ProductDescription().ToLower()}. " +
              $"{f.Lorem.Sentence()} Phù hợp cho {f.PickRandom("gia đình", "văn phòng", "cá nhân", "doanh nghiệp")}."
                );

      return faker.Generate(count);
  }

      // Tạo category chỉ từ Commerce.Categories của Bogus
        public static List<Category> GenerateSimple(int count = 8)
        {
            var faker = new Faker<Category>("vi")
    .RuleFor(c => c.Name, f =>
      {
   var name = f.Commerce.Categories(1)[0];
 return name.Length > 50 ? name.Substring(0, 50) : name;
        })
       .RuleFor(c => c.Description, f =>
         f.Lorem.Sentence(12) // Mô tả 12 từ
     );

    return faker.Generate(count);
   }
    }
}
