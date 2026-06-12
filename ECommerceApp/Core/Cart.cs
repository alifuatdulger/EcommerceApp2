using System.Collections.Generic;
using System.Linq;

namespace ECommerceApp.Core
{
    public class Cart
    {
        public List<Product> Products { get; set; } = new List<Product>();

        public void AddProduct(Product product)
        {
            Products.Add(product);
        }

        public decimal GetTotalPrice()
        {
            // BUG burada bilerek var
            return Products.Sum(x => x.Price) + 10;
        }
    }
}