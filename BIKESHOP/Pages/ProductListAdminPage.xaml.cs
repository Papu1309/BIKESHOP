using BIKESHOP.Model;
using BIKESHOP.Windows;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Data.Entity;

namespace BIKESHOP.Pages
{
    public partial class ProductListAdminPage : Page
    {
        private Users _currentUser;
        private List<Products> _allProducts;

        private string _currentDiscountFilter = "Все диапазоны";
        private string _currentSortPrice = "Без сортировки";
        private string _currentSortStock = "Без сортировки";
        private string _currentSearch = "";

        public ProductListAdminPage(Users user)
        {
            InitializeComponent();
            _currentUser = user;
            FioTbl.Text = $"Администратор: {user.FullName}";
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                if (ConnectionString.db == null)
                {
                    MessageBox.Show("База данных не подключена!");
                    return;
                }

                _allProducts = ConnectionString.db.Products
                    .Include("Categories")
                    .Include("Manufacturers")
                    .Include("Suppliers")
                    .ToList();

                if (_allProducts == null)
                    _allProducts = new List<Products>();

                ApplyFiltersAndSort();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
                ProductsLv.ItemsSource = new List<Products>();
            }
        }

        private void ApplyFiltersAndSort()
        {
            if (_allProducts == null) return;

            IEnumerable<Products> result = _allProducts;

            switch (_currentDiscountFilter)
            {
                case "0-11,99%":
                    result = result.Where(p => p.ActiveDiscount >= 0 && p.ActiveDiscount <= 11.99m);
                    break;
                case "12-18,99%":
                    result = result.Where(p => p.ActiveDiscount >= 12 && p.ActiveDiscount <= 18.99m);
                    break;
                case "19% и более":
                    result = result.Where(p => p.ActiveDiscount >= 19);
                    break;
            }

            if (!string.IsNullOrWhiteSpace(_currentSearch))
            {
                string search = _currentSearch.ToLower();
                result = result.Where(p =>
                    (p.ProductName != null && p.ProductName.ToLower().Contains(search)) ||
                    (p.Description != null && p.Description.ToLower().Contains(search)) ||
                    (p.UnitOfMeasure != null && p.UnitOfMeasure.ToLower().Contains(search)) ||
                    (p.Categories != null && p.Categories.CategoryName != null && p.Categories.CategoryName.ToLower().Contains(search)) ||
                    (p.Manufacturers != null && p.Manufacturers.Name != null && p.Manufacturers.Name.ToLower().Contains(search)) ||
                    (p.Suppliers != null && p.Suppliers.Name != null && p.Suppliers.Name.ToLower().Contains(search))
                );
            }

            if (_currentSortPrice == "Цена ↑")
                result = result.OrderBy(p => p.Price);
            else if (_currentSortPrice == "Цена ↓")
                result = result.OrderByDescending(p => p.Price);

            if (_currentSortStock == "Остаток ↑")
                result = result.OrderBy(p => p.StockQuantity);
            else if (_currentSortStock == "Остаток ↓")
                result = result.OrderByDescending(p => p.StockQuantity);

            ProductsLv.ItemsSource = result.ToList();
        }

        private void DeleteProduct(Products product)
        {
            if (product == null)
            {
                MessageBox.Show("Не выбран товар для удаления.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверяем, есть ли товар в заказах
            var orderDetails = ConnectionString.db.OrderDetails
                .Where(od => od.ProductCode == product.ProductCode)
                .ToList();

            if (orderDetails.Any())
            {
                int orderCount = orderDetails.Select(od => od.OrderNumber).Distinct().Count();
                MessageBox.Show($"Невозможно удалить товар \"{product.ProductName}\", так как он присутствует в {orderCount} заказах.\n\nСначала удалите заказы, содержащие этот товар.",
                    "Удаление запрещено", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить товар \"{product.ProductName}\"?\nЭто действие необратимо.",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    ConnectionString.db.Products.Remove(product);
                    ConnectionString.db.SaveChanges();
                    MessageBox.Show("Товар успешно удалён.", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadProducts();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // ----- Обработчики событий -----
        private void DiscountFilterCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DiscountFilterCmb.SelectedItem is ComboBoxItem item)
                _currentDiscountFilter = item.Content.ToString();
            ApplyFiltersAndSort();
        }

        private void SortPriceCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SortPriceCmb.SelectedItem is ComboBoxItem item)
                _currentSortPrice = item.Content.ToString();
            ApplyFiltersAndSort();
        }

        private void SortStockCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SortStockCmb.SelectedItem is ComboBoxItem item)
                _currentSortStock = item.Content.ToString();
            ApplyFiltersAndSort();
        }

        private void SearchTb_TextChanged(object sender, TextChangedEventArgs e)
        {
            _currentSearch = SearchTb.Text;
            ApplyFiltersAndSort();
        }

        private void OrdersBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrdersListPage(_currentUser));
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddProductWindow();
            addWindow.Owner = Window.GetWindow(this);
            addWindow.ShowDialog();
            LoadProducts();
        }

        private void DeleteProductBtn_Click(object sender, RoutedEventArgs e)
        {
            DeleteProduct(ProductsLv.SelectedItem as Products);
        }

        private void ProductsLv_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var product = ProductsLv.SelectedItem as Products;
            if (product != null)
            {
                var editWindow = new EditProductWindow(product);
                editWindow.Owner = Window.GetWindow(this);
                editWindow.ShowDialog();
                LoadProducts();
            }
        }

        private void EditMenuItem_Click(object sender, RoutedEventArgs e)
        {
            var product = ProductsLv.SelectedItem as Products;
            if (product != null)
            {
                var editWindow = new EditProductWindow(product);
                editWindow.Owner = Window.GetWindow(this);
                editWindow.ShowDialog();
                LoadProducts();
            }
        }

        private void DeleteMenuItem_Click(object sender, RoutedEventArgs e)
        {
            DeleteProduct(ProductsLv.SelectedItem as Products);
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthorizationPage());
        }
    }
}