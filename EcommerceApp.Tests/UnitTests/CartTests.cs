using NUnit.Framework;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.UnitTests
{
    public class CartTests
    {
        [Test]
        public void Cart_TotalPrice_ShouldBeCorrect()
        {
            var cart = new Cart();

            cart.AddProduct(new Product(1, "Keyboard", 1000, 2));
            cart.AddProduct(new Product(2, "Mouse", 500, 2));

            decimal total = cart.GetTotalPrice();

            Assert.AreEqual(1500, total);
        }

        [Test]
        public void Cart_ShouldContainAddedProduct()
        {
            var cart = new Cart();
            var product = new Product(1, "Monitor", 3000, 1);

            cart.AddProduct(product);

            Assert.AreEqual(1, cart.Products.Count);
        }

        [Test]
        public void Cart_ShouldContainTwoProducts()
        {
            var cart = new Cart();

            cart.AddProduct(new Product(1, "Monitor", 3000, 1));
            cart.AddProduct(new Product(2, "Mouse", 500, 1));

            Assert.AreEqual(2, cart.Products.Count);
        }

        [Test]
        public void Cart_TotalPrice_WithSingleProduct()
        {
            var cart = new Cart();

            cart.AddProduct(new Product(1, "Mouse", 500, 1));

            decimal total = cart.GetTotalPrice();

            Assert.AreEqual(500, total);
        }
    }
}