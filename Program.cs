using Microsoft.Extensions.DependencyInjection;
using PaymentApp.Controllers;
using PaymentApp.Interfaces;
using PaymentApp.Models;
using PaymentApp.Repositories;
using PaymentApp.Services;
using PaymentApp.Services.Notifications;
using PaymentApp.Services.PaymentMethods;

var serviceProvider = new ServiceCollection()
    .AddSingleton<IProductRepository, ProductRepository>()
    .AddTransient<INotificationService, EmailNotificationService>()
    .AddTransient<INotificationService, SMSNotificationService>()
    .AddTransient<IPaymentMethod, CreditCardPayment>()
    .AddTransient<IPaymentMethod, PayPalPayment>()
    .AddTransient<IDiscountService, DiscountService>()
    .AddTransient<CartController>()
    .AddTransient<CheckoutService>()
    .BuildServiceProvider();

var users = new List<User>
{
    new User("aditya", "aditya@example.com"),
    new User("sejal", "sejal@example.com"),
    new User("premiumuser","premium@example.com")
};



var userCarts = new Dictionary<string, IProductRepository>();

foreach (var user in users)
{
    userCarts[user.UserName] = new ProductRepository();
}


var cartController = new CartController();
var discountService = new DiscountService();


var creditCardPayment = new CreditCardPayment();
var payPalPayment = new PayPalPayment();
var emailNotificationService = new EmailNotificationService();
var smsNotificationService = new SMSNotificationService();


foreach (var user in users)
{
    var cart = userCarts[user.UserName];
    
    // Add products to the cart
    cartController.AddProductToCart(cart, user, "Product A", 100.00m);
    cartController.AddProductToCart(cart, user, "Product B", 50.00m);
    
    // Show the cart
    cartController.ShowCart(user, cart);
}


foreach (var user in users)
{
    var cart = userCarts[user.UserName];
    
    Console.WriteLine($"\nProcessing checkout for {user.UserName} using credit card and email...");
    var checkOut1= new CheckoutService(creditCardPayment, discountService,emailNotificationService);
    checkOut1.Checkout(user,cart);

    Console.WriteLine($"\nProcessing checkout for {user.UserName} with PayPal and SMS...");
    var checkOut2 = new CheckoutService(payPalPayment, discountService, smsNotificationService);
    checkOut2.Checkout(user,cart);
}

Console.WriteLine("\nCheckout process completed for all users.");
Console.ReadLine();


