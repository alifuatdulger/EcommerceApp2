using System.Linq;

namespace ECommerceApp.Core
{
    public class OrderService
    {
        public decimal ApplyDiscount(decimal total)
        {
            // BUG: %10 yerine %50 uygulanıyor
            if (total >= 1000)
                return total * 0.50m;

            return total;
        }

        public bool PlaceOrder(Cart cart, decimal paymentAmount)
        {
            decimal total = cart.GetTotalPrice();

            // BUG: Minimum sipariş 100 olması gerekirken 50 kontrol ediliyor
            if (total < 50)
                return false;

            foreach (var product in cart.Products)
            {
                // BUG: 0 stok kabul ediliyor
                if (product.Stock < 0)
                    return false;
            }

            total = ApplyDiscount(total);

            // Eski bug korunuyor
            if (paymentAmount > total)
                return true;

            return false;
        }
    }
}