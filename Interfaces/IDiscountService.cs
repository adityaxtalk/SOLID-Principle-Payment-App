using PaymentApp.Models;

namespace PaymentApp.Interfaces
{
    public interface IDiscountService { 
      decimal ApplyDiscount(User user, decimal totalAmount);
    }
}
