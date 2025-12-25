using System;
using System.Collections.Generic;
using System.Linq;
using BodyCareStore.Domain.Interfaces;
using BodyCareStore.Domain.Models;

namespace BodyCareStore.Infrastructure.Repositories
{
    public class InMemoryProductRepository : IProductRepository
    {
        private readonly List<Product> _products;

        public InMemoryProductRepository()
        {
            _products = new List<Product>();

            SeedTestProducts();
        }

        private void SeedTestProducts()
        {
            AddProduct(new Product("P001", "Aloe Vera Gel", "Nivea", 12.99m, 50, "Skincare"));
            AddProduct(new Product("P002", "Hair Repair Shampoo", "Pantene", 8.50m, 30, "Haircare"));
            AddProduct(new Product("P003", "Shea Butter Body Wash", "Dove", 6.75m, 40, "Body Wash"));
            AddProduct(new Product("P004", "Vanilla Body Lotion", "Vaseline", 9.99m, 35, "Lotion"));
            AddProduct(new Product("P005", "Ocean Breeze Perfume", "Calvin Klein", 55.00m, 15, "Perfume"));
            AddProduct(new Product("P006", "SPF 50 Sunscreen", "La Roche-Posay", 18.99m, 25, "Sunscreen"));
        }

        public void AddProduct(Product product)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (ProductExists(product.Id))
                throw new InvalidOperationException($"Product with ID {product.Id} already exists");

            _products.Add(product);
        }

        public void RemoveProduct(string productId)
        {
            if (string.IsNullOrWhiteSpace(productId))
                throw new ArgumentException("Product ID cannot be empty");

            var product = GetProductById(productId);
            if (product != null)
            {
                _products.Remove(product);
            }
        }

        public Product GetProductById(string productId)
        {
            if (string.IsNullOrWhiteSpace(productId))
                throw new ArgumentException("Product ID cannot be empty");

            return _products.FirstOrDefault(p => p.Id.Equals(productId, StringComparison.OrdinalIgnoreCase));
        }

        public List<Product> GetAllProducts()
        {
            return new List<Product>(_products);
        }

        public List<Product> FilterProducts(string brand, string id)
        {
            var filteredProducts = _products.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(brand))
            {
                filteredProducts = filteredProducts.Where(p =>
                    p.Brand.Contains(brand, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(id))
            {
                filteredProducts = filteredProducts.Where(p =>
                    p.Id.Contains(id, StringComparison.OrdinalIgnoreCase));
            }

            return filteredProducts.ToList();
        }

        public bool ProductExists(string productId)
        {
            if (string.IsNullOrWhiteSpace(productId))
                return false;

            return _products.Any(p => p.Id.Equals(productId, StringComparison.OrdinalIgnoreCase));
        }
    }
}
