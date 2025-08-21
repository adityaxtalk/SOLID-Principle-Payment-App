using PaymentApp.Interfaces;

namespace PaymentApp.Services.PaymentMethods
{
    public class PayPalPayment : IPaymentMethod
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine($"Processing PayPal payment of {amount:C}.");
        }
    }
}
