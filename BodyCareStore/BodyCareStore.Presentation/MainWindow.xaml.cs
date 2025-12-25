using System;
using System.Windows;
using System.Windows.Controls;
using BodyCareStore.Application.Services;

namespace BodyCareStore.Presentation
{
    public partial class MainWindow : Window
    {
        private readonly ProductService _productService;

        public MainWindow(ProductService productService)
        {
            InitializeComponent();
            _productService = productService ?? throw new ArgumentNullException(nameof(productService));
            LoadAllProducts();
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var id = ProductIdTextBox.Text.Trim();
                var name = ProductNameTextBox.Text.Trim();
                var brand = BrandTextBox.Text.Trim();
                var category = (CategoryComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

                if (!TryParseDecimal(PriceTextBox.Text, out decimal price))
                {
                    ShowErrorMessage("Please enter a valid price");
                    return;
                }

                if (!TryParseInt(QuantityTextBox.Text, out int quantity))
                {
                    ShowErrorMessage("Please enter a valid quantity");
                    return;
                }

                _productService.AddProduct(id, name, brand, price, quantity, category);
                ShowSuccessMessage("Product added successfully!");
                ClearInputFields();
                LoadAllProducts();
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }

        private void FilterButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var brand = FilterBrandTextBox.Text.Trim();
                var id = FilterIdTextBox.Text.Trim();

                var filteredProducts = _productService.FilterProducts(brand, id);
                ProductsDataGrid.ItemsSource = filteredProducts;
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }

        private void ShowAllButton_Click(object sender, RoutedEventArgs e)
        {
            FilterBrandTextBox.Clear();
            FilterIdTextBox.Clear();
            LoadAllProducts();
        }

        private void MarkSoldButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var button = sender as Button;
                var productId = button?.Tag?.ToString();

                if (string.IsNullOrWhiteSpace(productId))
                {
                    ShowErrorMessage("Invalid product ID");
                    return;
                }

                var result = MessageBox.Show(
                    $"Are you sure you want to mark product '{productId}' as sold?",
                    "Confirm Sale",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _productService.MarkProductAsSold(productId);
                    ShowSuccessMessage("Product marked as sold and removed from inventory!");
                    LoadAllProducts();
                }
            }
            catch (Exception ex)
            {
                ShowErrorMessage(ex.Message);
            }
        }

        private void LoadAllProducts()
        {
            try
            {
                var products = _productService.GetAllProducts();
                ProductsDataGrid.ItemsSource = products;
            }
            catch (Exception ex)
            {
                ShowErrorMessage($"Error loading products: {ex.Message}");
            }
        }

        private void ClearInputFields()
        {
            ProductIdTextBox.Clear();
            ProductNameTextBox.Clear();
            BrandTextBox.Clear();
            PriceTextBox.Clear();
            QuantityTextBox.Clear();
            CategoryComboBox.SelectedIndex = -1;
        }

        private bool TryParseDecimal(string input, out decimal result)
        {
            return decimal.TryParse(input, out result);
        }

        private bool TryParseInt(string input, out int result)
        {
            return int.TryParse(input, out result);
        }

        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        private void ShowSuccessMessage(string message)
        {
            MessageBox.Show(message, "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}