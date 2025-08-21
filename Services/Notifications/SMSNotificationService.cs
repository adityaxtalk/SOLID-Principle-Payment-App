using PaymentApp.Interfaces;

namespace PaymentApp.Services.Notifications
{
    public class SMSNotificationService : INotificationService
    {
        public void Notify(string message)
        {
            Console.WriteLine($"Sending SMS notification: {message}");
        }
    }
}
