using Microsoft.Win32;
using OOO_Posuda.DB;
using OOO_Posuda.Services;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace OOO_Posuda.Views
{
    public partial class AddEditProductWindow : Window
    {
        private DatabaseService _dbService;
        private Product _currentProduct;
        private bool _isEditMode;
        private string _selectedImagePath = "";

        public AddEditProductWindow()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            _isEditMode = false;
            _currentProduct = new Product();
            this.Title = "Добавление нового товара";
            TitleTextBlock.Text = "Добавление нового товара";
            ArticlePanel.Visibility = Visibility.Collapsed;
            LoadReferenceData();
        }

        public AddEditProductWindow(Product product)
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            _isEditMode = true;
            _currentProduct = product;
            this.Title = "Редактирование товара";
            TitleTextBlock.Text = "Редактирование товара";
            ArticlePanel.Visibility = Visibility.Visible;
            LoadReferenceData();
            LoadProductData();
        }

        private void LoadReferenceData()
        {
            try
            {
                var products = _dbService.GetProducts();

                var categories = products
                    .Select(p => p.ProductCategory)
                    .Where(c => !string.IsNullOrEmpty(c))
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();
                CategoryComboBox.ItemsSource = categories;

                var manufacturers = products
                    .Select(p => p.ProductManufacturer)
                    .Where(m => !string.IsNullOrEmpty(m))
                    .Distinct()
                    .OrderBy(m => m)
                    .ToList();
                ManufacturerComboBox.ItemsSource = manufacturers;

                var suppliers = products
                    .Select(p => p.Supplier)
                    .Where(s => !string.IsNullOrEmpty(s))
                    .Distinct()
                    .OrderBy(s => s)
                    .ToList();
                SupplierComboBox.ItemsSource = suppliers;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочных данных: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
            }
        }

        private void LoadProductData()
        {
            if (_currentProduct != null)
            {
                ArticleTextBox.Text = _currentProduct.ProductArticleNumber;
                NameTextBox.Text = _currentProduct.ProductName;
                CategoryComboBox.Text = _currentProduct.ProductCategory;
                ManufacturerComboBox.Text = _currentProduct.ProductManufacturer;
                SupplierComboBox.Text = _currentProduct.Supplier;
                UnitComboBox.Text = _currentProduct.UnitOfMeasure ?? "шт.";
                CostTextBox.Text = _currentProduct.ProductCost.ToString("F2");
                DiscountTextBox.Text = _currentProduct.ProductDiscountAmount?.ToString() ?? "0";
                QuantityTextBox.Text = _currentProduct.ProductQuantityInStock.ToString();
                DescriptionTextBox.Text = _currentProduct.ProductDescription;
                ActiveCheckBox.IsChecked = _currentProduct.ProductStatus != "Неактивен";

                if (!string.IsNullOrEmpty(_currentProduct.ProductPhoto))
                {
                    string imagePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                                                   "ProductImages",
                                                   _currentProduct.ProductPhoto);
                    if (File.Exists(imagePath))
                    {
                        ProductImage.Source = new BitmapImage(new Uri(imagePath));
                    }
                }
            }
        }

        private void SelectImageButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg|All files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == true)
            {
                _selectedImagePath = openFileDialog.FileName;
                ProductImage.Source = new BitmapImage(new Uri(_selectedImagePath));
            }
        }

        private string SaveImage()
        {
            if (string.IsNullOrEmpty(_selectedImagePath))
                return _currentProduct?.ProductPhoto ?? "";

            try
            {
                string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages");
                if (!Directory.Exists(imagesFolder))
                    Directory.CreateDirectory(imagesFolder);

                string extension = Path.GetExtension(_selectedImagePath);
                string fileName = $"{Guid.NewGuid()}{extension}";
                string destPath = Path.Combine(imagesFolder, fileName);

                using (var imageStream = File.OpenRead(_selectedImagePath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.StreamSource = imageStream;
                    bitmap.DecodePixelWidth = 300;
                    bitmap.DecodePixelHeight = 200;
                    bitmap.EndInit();

                    using (var fileStream = File.Create(destPath))
                    {
                        var encoder = new PngBitmapEncoder();
                        encoder.Frames.Add(BitmapFrame.Create(bitmap));
                        encoder.Save(fileStream);
                    }
                }

                if (_isEditMode && !string.IsNullOrEmpty(_currentProduct?.ProductPhoto))
                {
                    string oldPath = Path.Combine(imagesFolder, _currentProduct.ProductPhoto);
                    if (File.Exists(oldPath))
                        File.Delete(oldPath);
                }

                return fileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении изображения: {ex.Message}",
                              "Ошибка",
                              MessageBoxButton.OK,
                              MessageBoxImage.Error);
                return _currentProduct?.ProductPhoto ?? "";
            }
        }

        private bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите наименование товара", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(CategoryComboBox.Text))
            {
                MessageBox.Show("Выберите категорию", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(ManufacturerComboBox.Text))
            {
                MessageBox.Show("Выберите производителя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(SupplierComboBox.Text))
            {
                MessageBox.Show("Выберите поставщика", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!decimal.TryParse(CostTextBox.Text, out decimal cost) || cost < 0)
            {
                MessageBox.Show("Введите корректную стоимость (положительное число)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(DiscountTextBox.Text))
            {
                if (!byte.TryParse(DiscountTextBox.Text, out byte discount) || discount > 100)
                {
                    MessageBox.Show("Скидка должна быть числом от 0 до 100", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
            }

            if (!int.TryParse(QuantityTextBox.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество (целое неотрицательное число)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateData())
                return;

            try
            {
                if (!_isEditMode)
                {
                    _currentProduct.ProductArticleNumber = "PR" + DateTime.Now.Ticks.ToString().Substring(8);
                }

                _currentProduct.ProductName = NameTextBox.Text.Trim();
                _currentProduct.ProductCategory = CategoryComboBox.Text.Trim();
                _currentProduct.ProductManufacturer = ManufacturerComboBox.Text.Trim();
                _currentProduct.Supplier = SupplierComboBox.Text.Trim();
                _currentProduct.UnitOfMeasure = UnitComboBox.Text;
                _currentProduct.ProductCost = decimal.Parse(CostTextBox.Text);
                _currentProduct.ProductDiscountAmount = string.IsNullOrWhiteSpace(DiscountTextBox.Text)
                    ? (byte?)null
                    : byte.Parse(DiscountTextBox.Text);
                _currentProduct.ProductQuantityInStock = int.Parse(QuantityTextBox.Text);
                _currentProduct.ProductDescription = DescriptionTextBox.Text ?? "";
                _currentProduct.ProductStatus = ActiveCheckBox.IsChecked == true ? "активен" : "неактивен";

                string savedFileName = SaveImage();
                if (!string.IsNullOrEmpty(savedFileName))
                {
                    _currentProduct.ProductPhoto = savedFileName;
                }

                if (_isEditMode)
                {
                    _dbService.UpdateProduct(_currentProduct);
                    MessageBox.Show("Товар успешно обновлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    _dbService.AddProduct(_currentProduct);
                    MessageBox.Show("Товар успешно добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}