using NUnit.Framework;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.UnitTests
{
    public class BlackBoxTests
    {
        [Test]
        public void Payment_ShouldFail_WhenInsufficient()
        {
            var cart = new Cart();
            cart.AddProduct(new Product(1, "Phone", 3000, 2));

            var service = new OrderService();

            bool result = service.PlaceOrder(cart, 1000);

            Assert.IsFalse(result);
        }

        [Test]
        public void Payment_ShouldSucceed_WhenEnoughMoneyProvided()
        {
            var cart = new Cart();
            cart.AddProduct(new Product(1, "Phone", 3000, 2));

            var service = new OrderService();

            bool result = service.PlaceOrder(cart, 4000);

            Assert.IsTrue(result);
        }

        [Test]
        public void Order_ShouldFail_WhenStockIsZero()
        {
            var cart = new Cart();
            cart.AddProduct(new Product(1, "Phone", 3000, 0));

            var service = new OrderService();

            bool result = service.PlaceOrder(cart, 4000);

            Assert.IsFalse(result);
        }

        [Test]
        public void Order_ShouldFail_WhenBelowMinimumOrderAmount()
        {
            var cart = new Cart();
            cart.AddProduct(new Product(1, "Cable", 90, 5));

            var service = new OrderService();

            bool result = service.PlaceOrder(cart, 100);

            Assert.IsFalse(result);
        }
    }
}