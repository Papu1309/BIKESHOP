using BIKESHOP.Model;
using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace BIKESHOP.Windows
{
    public partial class AddProductWindow : Window
    {
        private string _selectedPhotoPath = null;

        public AddProductWindow()
        {
            InitializeComponent();
            LoadComboBoxes();
        }

        private void LoadComboBoxes()
        {
            CategoryCmb.ItemsSource = ConnectionString.db.Categories.ToList();
            ManufacturerCmb.ItemsSource = ConnectionString.db.Manufacturers.ToList();
            SupplierCmb.ItemsSource = ConnectionString.db.Suppliers.ToList();
        }

        private void ChoosePhotoBtn_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Filter = "Image Files|*.jpg;*.jpeg;*.png";
            if (dialog.ShowDialog() == true)
            {
                _selectedPhotoPath = dialog.FileName;
                var bitmap = new BitmapImage(new Uri(_selectedPhotoPath));
                ProductImage.Source = bitmap;
            }
        }

        private string SavePhoto()
        {
            if (string.IsNullOrEmpty(_selectedPhotoPath)) return null;

            string fileName = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(_selectedPhotoPath);
            string resourcesPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");

            if (!System.IO.Directory.Exists(resourcesPath))
                System.IO.Directory.CreateDirectory(resourcesPath);

            string destPath = System.IO.Path.Combine(resourcesPath, fileName);
            System.IO.File.Copy(_selectedPhotoPath, destPath, true);

            return $"/Resources/{fileName}";
        }

        private bool ValidateInput(out string errorMessage)
        {
            errorMessage = string.Empty;

            // Артикул
            if (string.IsNullOrWhiteSpace(ProductCodeTb.Text))
            {
                errorMessage = "Артикул не может быть пустым.";
                return false;
            }

            // Проверка уникальности артикула
            if (ConnectionString.db.Products.Any(p => p.ProductCode == ProductCodeTb.Text.Trim()))
            {
                errorMessage = "Товар с таким артикулом уже существует.";
                return false;
            }

            // Наименование
            if (string.IsNullOrWhiteSpace(ProductNameTb.Text))
            {
                errorMessage = "Наименование товара обязательно.";
                return false;
            }

            // Категория
            if (CategoryCmb.SelectedItem == null)
            {
                errorMessage = "Выберите категорию.";
                return false;
            }

            // Производитель
            if (ManufacturerCmb.SelectedItem == null)
            {
                errorMessage = "Выберите производителя.";
                return false;
            }

            // Поставщик
            if (SupplierCmb.SelectedItem == null)
            {
                errorMessage = "Выберите поставщика.";
                return false;
            }

            // Единица измерения
            if (string.IsNullOrWhiteSpace(UnitTb.Text))
            {
                errorMessage = "Укажите единицу измерения.";
                return false;
            }

            // Цена
            if (!decimal.TryParse(PriceTb.Text, out decimal price) || price <= 0)
            {
                errorMessage = "Цена должна быть положительным числом.";
                return false;
            }

            // Скидка
            if (!int.TryParse(DiscountTb.Text, out int discount) || discount < 0 || discount > 100)
            {
                errorMessage = "Скидка должна быть целым числом от 0 до 100.";
                return false;
            }

            // Количество
            if (!int.TryParse(StockTb.Text, out int stock) || stock < 0)
            {
                errorMessage = "Количество на складе не может быть отрицательным.";
                return false;
            }

            return true;
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!ValidateInput(out string error))
                {
                    MessageBox.Show(error, "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var product = new Products
                {
                    ProductCode = ProductCodeTb.Text.Trim(),
                    ProductName = ProductNameTb.Text.Trim(),
                    CategoryID = ((Categories)CategoryCmb.SelectedItem).CategoryID,
                    ManufacturerID = ((Manufacturers)ManufacturerCmb.SelectedItem).ManufacturerID,
                    SupplierID = ((Suppliers)SupplierCmb.SelectedItem).SupplierID,
                    UnitOfMeasure = UnitTb.Text.Trim(),
                    Price = decimal.Parse(PriceTb.Text),
                    ActiveDiscount = int.Parse(DiscountTb.Text),
                    StockQuantity = int.Parse(StockTb.Text),
                    Description = DescriptionTb.Text?.Trim(),
                    Photo = SavePhoto()
                };

                ConnectionString.db.Products.Add(product);
                ConnectionString.db.SaveChanges();
                MessageBox.Show("Товар успешно добавлен!", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}