using PaymentApp.Interfaces;
using PaymentApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PaymentApp.Repositories
{
    public class ProductRepository:IProductRepository
    {
        private readonly List<Product> _products = new List<Product>();

        public void AddProduct(Product product) { 
          _products.Add(product);  
        }

        public List<Product> GetProducts() {
            return _products;
        }

        public decimal GetTotalPrice()
        {
            return _products.Sum(p => p.Price);
        }
    }
}
