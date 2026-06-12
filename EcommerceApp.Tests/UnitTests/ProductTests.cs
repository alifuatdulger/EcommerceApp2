using NUnit.Framework;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.UnitTests
{
    public class ProductTests
    {
        [Test]
        public void Product_ShouldBeAvailable_WhenStockEqualsQuantity()
        {
            var product = new Product(1, "Mouse", 500, 5);

            bool result = product.IsAvailable(5);

            Assert.IsTrue(result);
        }

        [Test]
        public void Product_ShouldNotBeAvailable_WhenQuantityGreaterThanStock()
        {
            var product = new Product(1, "Mouse", 500, 5);

            bool result = product.IsAvailable(6);

            Assert.IsFalse(result);
        }

        [Test]
        public void Product_ShouldBeAvailable_WhenStockGreaterThanQuantity()
        {
            var product = new Product(1, "Mouse", 500, 10);

            bool result = product.IsAvailable(5);

            Assert.IsTrue(result);
        }

        [Test]
        public void Product_ShouldNotBeAvailable_WhenStockIsZero()
        {
            var product = new Product(1, "Mouse", 500, 0);

            bool result = product.IsAvailable(1);

            Assert.IsFalse(result);
        }
    }
}