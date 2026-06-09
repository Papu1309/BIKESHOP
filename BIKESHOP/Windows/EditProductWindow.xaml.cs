using BIKESHOP.Model;
using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media.Imaging;

namespace BIKESHOP.Windows
{
    public partial class EditProductWindow : Window
    {
        private Products _product;
        private string _selectedPhotoPath = null;

        public EditProductWindow(Products product)
        {
            InitializeComponent();
            _product = product;
            LoadComboBoxes();
            LoadProductData();
        }

        private void LoadComboBoxes()
        {
            CategoryCmb.ItemsSource = ConnectionString.db.Categories.ToList();
            ManufacturerCmb.ItemsSource = ConnectionString.db.Manufacturers.ToList();
            SupplierCmb.ItemsSource = ConnectionString.db.Suppliers.ToList();
        }

        private void LoadProductData()
        {
            ProductCodeTb.Text = _product.ProductCode;
            ProductCodeTb.IsEnabled = false; // Артикул нельзя менять

            ProductNameTb.Text = _product.ProductName;
            CategoryCmb.SelectedValue = _product.CategoryID;
            ManufacturerCmb.SelectedValue = _product.ManufacturerID;
            SupplierCmb.SelectedValue = _product.SupplierID;
            UnitTb.Text = _product.UnitOfMeasure;
            PriceTb.Text = _product.Price.ToString();
            DiscountTb.Text = _product.ActiveDiscount.ToString();
            StockTb.Text = _product.StockQuantity.ToString();
            DescriptionTb.Text = _product.Description;

            if (!string.IsNullOrEmpty(_product.Photo))
            {
                try
                {
                    ProductImage.Source = new BitmapImage(new Uri(_product.Photo, UriKind.Relative));
                }
                catch { }
            }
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

        private string SaveNewPhoto()
        {
            if (string.IsNullOrEmpty(_selectedPhotoPath)) return _product.Photo;

            // Удаляем старое фото
            if (!string.IsNullOrEmpty(_product.Photo))
            {
                string oldPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                    _product.Photo.TrimStart('/'));
                if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
            }

            string fileName = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(_selectedPhotoPath);
            string destPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", fileName);
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(destPath));
            System.IO.File.Copy(_selectedPhotoPath, destPath, true);
            return $"/Resources/{fileName}";
        }

        private bool ValidateInput(out string errorMessage)
        {
            errorMessage = string.Empty;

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

                _product.ProductName = ProductNameTb.Text.Trim();
                _product.CategoryID = ((Categories)CategoryCmb.SelectedItem).CategoryID;
                _product.ManufacturerID = ((Manufacturers)ManufacturerCmb.SelectedItem).ManufacturerID;
                _product.SupplierID = ((Suppliers)SupplierCmb.SelectedItem).SupplierID;
                _product.UnitOfMeasure = UnitTb.Text.Trim();
                _product.Price = decimal.Parse(PriceTb.Text);
                _product.ActiveDiscount = int.Parse(DiscountTb.Text);
                _product.StockQuantity = int.Parse(StockTb.Text);
                _product.Description = DescriptionTb.Text?.Trim();
                _product.Photo = SaveNewPhoto();

                ConnectionString.db.SaveChanges();
                MessageBox.Show("Товар успешно обновлён!", "Успех",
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