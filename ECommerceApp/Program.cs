using System;
using ECommerceApp.Core;

namespace ECommerceApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var product = new Product(1, "Laptop", 5000, 3);

            var cart = new Cart();
            cart.AddProduct(product);

            var orderService = new OrderService();

            bool result = orderService.PlaceOrder(cart, 5000);

            Console.WriteLine(
                result ? "Sipariş Başarılı" : "Sipariş Başarısız"
            );
        }
    }
}