using E_commerce.Models;

namespace E_commerce.ViewModels
{
    public class ProductDetailVM
    {
       public Product Product { get; set; }

        public List<Product> RelatedProducts { get; set; }
    }
}
