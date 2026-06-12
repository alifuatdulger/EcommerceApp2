using NUnit.Framework;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.IntegrationTests
{
    public class CheckoutIntegrationTests
    {
        [Test]
        public void FullCheckout_ShouldWork_WhenEverythingIsCorrect()
        {
            var product = new Product(1, "Laptop", 5000, 2);
            var cart = new Cart();

            cart.AddProduct(product);

            var service = new OrderService();

            bool result = service.PlaceOrder(cart, 5010);

            Assert.IsTrue(result);
        }

        [Test]
        public void FullCheckout_ShouldFail_WhenPaymentIsInsufficient()
        {
            var product = new Product(1, "Laptop", 5000, 2);
            var cart = new Cart();

            cart.AddProduct(product);

            var service = new OrderService();

            bool result = service.PlaceOrder(cart, 1000);

            Assert.IsFalse(result);
        }

        [Test]
        public void FullCheckout_ShouldFail_WhenStockIsZero()
        {
            var product = new Product(1, "Laptop", 5000, 0);
            var cart = new Cart();

            cart.AddProduct(product);

            var service = new OrderService();

            bool result = service.PlaceOrder(cart, 6000);

            Assert.IsFalse(result);
        }

        [Test]
        public void FullCheckout_ShouldFail_WhenBelowMinimumOrder()
        {
            var product = new Product(1, "Cable", 90, 5);
            var cart = new Cart();

            cart.AddProduct(product);

            var service = new OrderService();

            bool result = service.PlaceOrder(cart, 100);

            Assert.IsFalse(result);
        }

        [Test]
        public void FullCheckout_ShouldApplyDiscount()
        {
            var product = new Product(1, "Laptop", 1500, 5);
            var cart = new Cart();

            cart.AddProduct(product);

            var service = new OrderService();

            bool result = service.PlaceOrder(cart, 1400);

            Assert.IsTrue(result);
        }
    }
}