using NUnit.Framework;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.UnitTests
{
    public class OrderServiceTests
    {
        [Test]
        public void Order_ShouldSucceed_WhenPaymentEqualsTotal()
        {
            var cart = new Cart();
            cart.AddProduct(new Product(1, "SSD", 1000, 2));

            var service = new OrderService();

            bool result = service.PlaceOrder(cart, 1010);

            Assert.IsTrue(result);
        }

        [Test]
        public void Order_ShouldFail_WhenPaymentIsLessThanTotal()
        {
            var cart = new Cart();
            cart.AddProduct(new Product(1, "SSD", 1000, 2));

            var service = new OrderService();

            bool result = service.PlaceOrder(cart, 500);

            Assert.IsFalse(result);
        }

        [Test]
        public void Discount_ShouldBeApplied_WhenTotalIs1000()
        {
            var service = new OrderService();

            decimal result = service.ApplyDiscount(1000);

            Assert.AreEqual(900, result);
        }

        [Test]
        public void Discount_ShouldBeApplied_WhenTotalGreaterThan1000()
        {
            var service = new OrderService();

            decimal result = service.ApplyDiscount(1500);

            Assert.AreEqual(1350, result);
        }

        [Test]
        public void Discount_ShouldNotBeApplied_WhenTotalLessThan1000()
        {
            var service = new OrderService();

            decimal result = service.ApplyDiscount(900);

            Assert.AreEqual(900, result);
        }

        [Test]
        public void Order_ShouldFail_WhenStockIsZero()
        {
            var cart = new Cart();

            cart.AddProduct(new Product(1, "Laptop", 5000, 0));

            var service = new OrderService();

            bool result = service.PlaceOrder(cart, 5000);

            Assert.IsFalse(result);
        }

        [Test]
        public void Order_ShouldFail_WhenOrderAmountBelowMinimum()
        {
            var cart = new Cart();

            cart.AddProduct(new Product(1, "Cable", 90, 5));

            var service = new OrderService();

            bool result = service.PlaceOrder(cart, 90);

            Assert.IsFalse(result);
        }

        [Test]
        public void Order_ShouldSucceed_WhenOrderAmountAboveMinimum()
        {
            var cart = new Cart();

            cart.AddProduct(new Product(1, "Cable", 150, 5));

            var service = new OrderService();

            bool result = service.PlaceOrder(cart, 200);

            Assert.IsTrue(result);
        }
    }
}