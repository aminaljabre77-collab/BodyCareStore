using System;

namespace BodyCareStore.Domain.Models
{
    public class Product
    {
        private string _id;
        private string _name;
        private string _brand;
        private decimal _price;
        private int _quantity;
        private string _category;
        private DateTime _addedDate;

        public string Id
        {
            get => _id;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Product ID cannot be empty");
                _id = value;
            }
        }

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Product name cannot be empty");
                _name = value;
            }
        }

        public string Brand
        {
            get => _brand;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Brand cannot be empty");
                _brand = value;
            }
        }

        public decimal Price
        {
            get => _price;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Price cannot be negative");
                _price = value;
            }
        }

        public int Quantity
        {
            get => _quantity;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Quantity cannot be negative");
                _quantity = value;
            }
        }

        public string Category
        {
            get => _category;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Category cannot be empty");
                _category = value;
            }
        }

        public DateTime AddedDate
        {
            get => _addedDate;
            set => _addedDate = value;
        }

        public Product(string id, string name, string brand, decimal price, int quantity, string category)
        {
            Id = id;
            Name = name;
            Brand = brand;
            Price = price;
            Quantity = quantity;
            Category = category;
            AddedDate = DateTime.Now;
        }

        public Product()
        {
            AddedDate = DateTime.Now;
        }
    }
}