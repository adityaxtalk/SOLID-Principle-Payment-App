using PaymentApp.Interfaces;
using PaymentApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentApp.Controllers
{
    public class CartController
    {
        private readonly Dictionary<string, IProductRepository> _userCarts = new Dictionary<string, IProductRepository>();
       
       

        public void AddProductToCart(IProductRepository cart,User user,string name, decimal price)
        {
            var product = new Product(name, price);
            cart.AddProduct(product);
            Console.WriteLine($"Product {product.Name} added to {user.UserName} cart.");
        }

        public void ShowCart(User user, IProductRepository cart)
        {
            Console.WriteLine($"Products in {user.UserName} cart:");
            foreach (var product in cart.GetProducts())
            {
                Console.WriteLine($"- {product.Name}: {product.Price:C}");
            }

            Console.WriteLine($"Total price: {cart.GetTotalPrice():C}");
        }
    }
}
