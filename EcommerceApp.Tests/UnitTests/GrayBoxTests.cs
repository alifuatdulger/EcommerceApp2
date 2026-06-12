using NUnit.Framework;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.UnitTests
{
    public class GrayBoxTests
    {
        [Test]
        public void Cart_Total_ShouldIncludeHiddenBugFee()
        {
            var cart = new Cart();

            cart.AddProduct(new Product(1, "Tablet", 2000, 1));

            decimal total = cart.GetTotalPrice();

            Assert.AreEqual(2010, total);
        }

        [Test]
        public void Cart_Total_WithTwoProducts_ShouldIncludeBugFee()
        {
            var cart = new Cart();

            cart.AddProduct(new Product(1, "Tablet", 2000, 1));
            cart.AddProduct(new Product(2, "Mouse", 500, 1));

            decimal total = cart.GetTotalPrice();

            Assert.AreEqual(2510, total);
        }

        [Test]
        public void Discount_Bug_ShouldReturnHalfPrice()
        {
            var service = new OrderService();

            decimal result = service.ApplyDiscount(1000);

            Assert.AreEqual(500, result);
        }

        [Test]
        public void Discount_Bug_ShouldReturnHalfPrice_ForHigherAmounts()
        {
            var service = new OrderService();

            decimal result = service.ApplyDiscount(2000);

            Assert.AreEqual(1000, result);
        }
    }
}