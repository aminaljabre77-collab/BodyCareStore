using System.Collections.Generic;
using BodyCareStore.Domain.Models;

namespace BodyCareStore.Domain.Interfaces
{
    public interface IProductRepository
    {
        void AddProduct(Product product);
        void RemoveProduct(string productId);
        Product GetProductById(string productId);
        List<Product> GetAllProducts();
        List<Product> FilterProducts(string brand, string id);
        bool ProductExists(string productId);
    }
}