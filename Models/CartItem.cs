using Microsoft.Identity.Client;

namespace E_commerce.Models
{
    public class CartItem
    {
        public Product? Product { get; set; }
        public int Quantity { get; set; }
    }
}
