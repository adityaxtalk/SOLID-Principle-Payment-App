using PaymentApp.Interfaces;
using PaymentApp.Models;

namespace PaymentApp.Services
{
    public class CheckoutService { 
      private readonly IPaymentMethod _paymentMethod;
      private readonly IDiscountService _discountService;
      private readonly INotificationService _notificationService;

        public CheckoutService(IPaymentMethod paymentMethod, IDiscountService discountService, INotificationService notificationService)
        {
            _paymentMethod = paymentMethod;
            _discountService = discountService;
            _notificationService = notificationService;
        }

        public void Checkout(User user, IProductRepository cart)
        {
            var total = cart.GetTotalPrice();
            total = _discountService.ApplyDiscount(user, total);
            _paymentMethod.Pay(total);
            _notificationService.Notify($"{user.UserName}, payment of {total:C} has been processed successfully.");
        }

    }
}
