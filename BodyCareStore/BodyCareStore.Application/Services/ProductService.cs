using System;
using System.Collections.Generic;
using BodyCareStore.Domain.Interfaces;
using BodyCareStore.Domain.Models;

namespace BodyCareStore.Application.Services
{
    public class ProductService
    {
        private readonly IProductRepository _productRepository;

        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository ?? throw new ArgumentNullException(nameof(productRepository));
        }

        public void AddProduct(string id, string name, string brand, decimal price, int quantity, string category)
        {
            ValidateProductInput(id, name, brand, category);
            ValidatePriceAndQuantity(price, quantity);

            var product = new Product(id, name, brand, price, quantity, category);
            _productRepository.AddProduct(product);
        }

        public void MarkProductAsSold(string productId)
        {
            if (string.IsNullOrWhiteSpace(productId))
                throw new ArgumentException("Product ID cannot be empty");

            var product = _productRepository.GetProductById(productId);
            if (product == null)
                throw new InvalidOperationException($"Product with ID {productId} not found");

            _productRepository.RemoveProduct(productId);
        }

        public List<Product> GetAllProducts()
        {
            return _productRepository.GetAllProducts();
        }

        public List<Product> FilterProducts(string brand, string id)
        {
            if (string.IsNullOrWhiteSpace(brand) && string.IsNullOrWhiteSpace(id))
                return GetAllProducts();

            return _productRepository.FilterProducts(brand, id);
        }

        public Product GetProductById(string productId)
        {
            if (string.IsNullOrWhiteSpace(productId))
                throw new ArgumentException("Product ID cannot be empty");

            return _productRepository.GetProductById(productId);
        }

        private void ValidateProductInput(string id, string name, string brand, string category)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Product ID is required");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name is required");

            if (string.IsNullOrWhiteSpace(brand))
                throw new ArgumentException("Brand is required");

            if (string.IsNullOrWhiteSpace(category))
                throw new ArgumentException("Category is required");
        }

        private void ValidatePriceAndQuantity(decimal price, int quantity)
        {
            if (price <= 0)
                throw new ArgumentException("Price must be greater than zero");

            if (quantity < 0)
                throw new ArgumentException("Quantity cannot be negative");
        }
    }
}