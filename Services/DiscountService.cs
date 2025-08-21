using PaymentApp.Interfaces;
using PaymentApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace PaymentApp.Services
{
    public class DiscountService:IDiscountService
    {
        public decimal ApplyDiscount(User user, decimal totalPrice)
        {
            if (user.UserName.ToLower() == "premiumuser")
            {
                // Apply a 10% discount for premium users
                decimal discount = totalPrice * 0.10m;
                Console.WriteLine($"Applying a discount of {discount:C} for premium user {user.UserName}.");
                return totalPrice - discount;
            }
            else
            {
                Console.WriteLine($"No discount applied for user {user.UserName}.");
                return totalPrice;
            }
        }
    }
}
