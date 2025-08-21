using PaymentApp.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentApp.Services.PaymentMethods
{


    public class CreditCardPayment:IPaymentMethod
    {

        public void Pay(decimal amount)
        {
            Console.WriteLine($"Processing credit card payment of {amount:C}.");
        }
    }
}
