using PaymentApp.Models;

namespace PaymentApp.Interfaces
{
    public interface IProductRepository
    {
        void AddProduct(Product product);

        decimal GetTotalPrice();
        List<Product> GetProducts();
    }
}
