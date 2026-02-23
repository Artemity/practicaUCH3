using OOO_Posuda.Helpers;
using OOO_Posuda.DB;
using OOO_Posuda.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace OOO_Posuda.Views
{
    public partial class ProductsWindow : Window
    {
        private DatabaseService _dbService;
        private List<Product> _allProducts = new List<Product>();
        private List<Product> _filteredProducts = new List<Product>();

        public ProductsWindow()
        {
            try
            {
                InitializeComponent();

                // Проверяем инициализацию компонентов
                if (ProductsListBox == null)  // Изменили на ProductsList
                {
                    MessageBox.Show("Ошибка инициализации списка товаров", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                _dbService = new DatabaseService();
                LoadData();
                LoadManufacturers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            try
            {
                _allProducts = _dbService.GetProducts() ?? new List<Product>();
                _filteredProducts = new List<Product>(_allProducts);
                UpdateProductsDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void LoadManufacturers()
        {
            try
            {
                var manufacturers = _dbService.GetManufacturers() ?? new List<string>();
                manufacturers.Insert(0, "Все производители");

                if (ManufacturerFilterComboBox != null)
                {
                    ManufacturerFilterComboBox.ItemsSource = manufacturers;
                    ManufacturerFilterComboBox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки производителей: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void UpdateProductsDisplay()
        {
            try
            {
                if (ProductsListBox != null)  
                {
                    ProductsListBox.ItemsSource = null;
                    ProductsListBox.ItemsSource = _filteredProducts;

                    if (CountTextBlock != null)
                    {
                        CountTextBlock.Text = $"{_filteredProducts.Count} из {_allProducts.Count}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления списка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilters()
        {
            try
            {
                if (_allProducts == null || _allProducts.Count == 0)
                {
                    _filteredProducts = new List<Product>();
                    UpdateProductsDisplay();
                    return;
                }

                IEnumerable<Product> query = _allProducts;

                // Поиск
                if (SearchTextBox != null)
                {
                    string searchText = SearchTextBox.Text?.ToLower() ?? "";
                    if (!string.IsNullOrWhiteSpace(searchText))
                    {
                        query = query.Where(p =>
                            (p.ProductName?.ToLower().Contains(searchText) ?? false) ||
                            (p.ProductDescription?.ToLower().Contains(searchText) ?? false) ||
                            (p.ProductManufacturer?.ToLower().Contains(searchText) ?? false) ||
                            (p.ProductCategory?.ToLower().Contains(searchText) ?? false));
                    }
                }

                // Фильтр по производителю
                if (ManufacturerFilterComboBox != null && ManufacturerFilterComboBox.SelectedItem != null)
                {
                    string selectedManufacturer = ManufacturerFilterComboBox.SelectedItem.ToString() ?? "";
                    if (!string.IsNullOrEmpty(selectedManufacturer) && selectedManufacturer != "Все производители")
                    {
                        query = query.Where(p => p.ProductManufacturer == selectedManufacturer);
                    }
                }

                // Сортировка
                if (SortComboBox != null)
                {
                    int sortIndex = SortComboBox.SelectedIndex;
                    if (sortIndex == 1)
                    {
                        query = query.OrderBy(p => p.ProductCost);
                    }
                    else if (sortIndex == 2)
                    {
                        query = query.OrderByDescending(p => p.ProductCost);
                    }
                }

                _filteredProducts = query.ToList();
                UpdateProductsDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при фильтрации: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // Обработчики событий
        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void Filter_Changed(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void Sort_Changed(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var editWindow = new AddEditProductWindow();
                if (editWindow.ShowDialog() == true)
                {
                    LoadData();
                    LoadManufacturers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна добавления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EditProductButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button button && button.Tag is string article)
                {
                    var product = _allProducts.FirstOrDefault(p => p.ProductArticleNumber == article);
                    if (product != null)
                    {
                        var editWindow = new AddEditProductWindow(product);
                        if (editWindow.ShowDialog() == true)
                        {
                            LoadData();
                            LoadManufacturers();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при открытии окна редактирования: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (sender is Button button && button.Tag is Product product)
                {
                    var result = MessageBox.Show(
                        $"Вы действительно хотите удалить товар '{product.ProductName}'?",
                        "Подтверждение удаления",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        _dbService.DeleteProduct(product);

                        if (!string.IsNullOrEmpty(product.ProductPhoto))
                        {
                            string imagePath = System.IO.Path.Combine(
                                AppDomain.CurrentDomain.BaseDirectory,
                                "ProductImages",
                                product.ProductPhoto);
                            if (File.Exists(imagePath))
                            {
                                File.Delete(imagePath);
                            }
                        }

                        MessageBox.Show("Товар успешно удален",
                                      "Успех",
                                      MessageBoxButton.OK,
                                      MessageBoxImage.Information);

                        LoadData();
                        LoadManufacturers();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }
    }
}