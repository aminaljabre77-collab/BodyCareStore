using System;
using Xunit;
using BodyCareStore.Application.Services;
using BodyCareStore.Infrastructure.Repositories;
using BodyCareStore.Domain.Interfaces;

namespace BodyCareStore.Tests
{
    public class ProductServiceTests
    {
        private readonly IProductRepository _repository;
        private readonly ProductService _productService;

        public ProductServiceTests()
        {
            _repository = new InMemoryProductRepository();
            _productService = new ProductService(_repository);
        }

        [Fact]
        public void AddProduct_ValidProduct_AddsSuccessfully()
        {
            _productService.AddProduct("P001", "Face Cream", "Nivea", 19.99m, 10, "Skincare");

            var products = _productService.GetAllProducts();
            Assert.Single(products);
            Assert.Equal("P001", products[0].Id);
        }

        [Fact]
        public void AddProduct_DuplicateId_ThrowsException()
        {
            _productService.AddProduct("P001", "Face Cream", "Nivea", 19.99m, 10, "Skincare");

            Assert.Throws<InvalidOperationException>(() =>
                _productService.AddProduct("P001", "Body Lotion", "Dove", 15.99m, 5, "Lotion"));
        }

        [Fact]
        public void AddProduct_EmptyId_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                _productService.AddProduct("", "Face Cream", "Nivea", 19.99m, 10, "Skincare"));
        }

        [Fact]
        public void AddProduct_NegativePrice_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                _productService.AddProduct("P001", "Face Cream", "Nivea", -19.99m, 10, "Skincare"));
        }

        [Fact]
        public void AddProduct_ZeroPrice_ThrowsException()
        {
            Assert.Throws<ArgumentException>(() =>
                _productService.AddProduct("P001", "Face Cream", "Nivea", 0m, 10, "Skincare"));
        }

        [Fact]
        public void MarkProductAsSold_ExistingProduct_RemovesProduct()
        {
            _productService.AddProduct("P001", "Face Cream", "Nivea", 19.99m, 10, "Skincare");
            _productService.MarkProductAsSold("P001");

            var products = _productService.GetAllProducts();
            Assert.Empty(products);
        }

        [Fact]
        public void MarkProductAsSold_NonExistingProduct_ThrowsException()
        {
            Assert.Throws<InvalidOperationException>(() =>
                _productService.MarkProductAsSold("P999"));
        }

        [Fact]
        public void FilterProducts_ByBrand_ReturnsMatchingProducts()
        {
            _productService.AddProduct("P001", "Face Cream", "Nivea", 19.99m, 10, "Skincare");
            _productService.AddProduct("P002", "Body Lotion", "Dove", 15.99m, 5, "Lotion");
            _productService.AddProduct("P003", "Hand Cream", "Nivea", 9.99m, 15, "Skincare");

            var filtered = _productService.FilterProducts("Nivea", null);

            Assert.Equal(2, filtered.Count);
            Assert.All(filtered, p => Assert.Equal("Nivea", p.Brand));
        }

        [Fact]
        public void FilterProducts_ById_ReturnsMatchingProducts()
        {
            _productService.AddProduct("P001", "Face Cream", "Nivea", 19.99m, 10, "Skincare");
            _productService.AddProduct("P002", "Body Lotion", "Dove", 15.99m, 5, "Lotion");

            var filtered = _productService.FilterProducts(null, "P001");

            Assert.Single(filtered);
            Assert.Equal("P001", filtered[0].Id);
        }

        [Fact]
        public void FilterProducts_ByBrandAndId_ReturnsMatchingProducts()
        {
            _productService.AddProduct("P001", "Face Cream", "Nivea", 19.99m, 10, "Skincare");
            _productService.AddProduct("P002", "Body Lotion", "Nivea", 15.99m, 5, "Lotion");

            var filtered = _productService.FilterProducts("Nivea", "P001");

            Assert.Single(filtered);
            Assert.Equal("P001", filtered[0].Id);
            Assert.Equal("Nivea", filtered[0].Brand);
        }

        [Fact]
        public void GetAllProducts_ReturnsAllProducts()
        {
            _productService.AddProduct("P001", "Face Cream", "Nivea", 19.99m, 10, "Skincare");
            _productService.AddProduct("P002", "Body Lotion", "Dove", 15.99m, 5, "Lotion");
            _productService.AddProduct("P003", "Shampoo", "Pantene", 12.99m, 8, "Haircare");

            var products = _productService.GetAllProducts();

            Assert.Equal(3, products.Count);
        }

        [Fact]
        public void GetProductById_ExistingProduct_ReturnsProduct()
        {
            _productService.AddProduct("P001", "Face Cream", "Nivea", 19.99m, 10, "Skincare");

            var product = _productService.GetProductById("P001");

            Assert.NotNull(product);
            Assert.Equal("Face Cream", product.Name);
        }

        [Fact]
        public void GetProductById_NonExistingProduct_ReturnsNull()
        {
            var product = _productService.GetProductById("P999");

            Assert.Null(product);
        }
    }
}