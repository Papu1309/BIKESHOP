using BIKESHOP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;

namespace BIKESHOP.Pages
{
    public partial class ProductListManagerPage : Page
    {
        private Users _currentUser;
        private List<Products> _allProducts;

        private string _currentDiscountFilter = "Все диапазоны";
        private string _currentSortPrice = "Без сортировки";
        private string _currentSortStock = "Без сортировки";
        private string _currentSearch = "";

        public ProductListManagerPage(Users user)
        {
            InitializeComponent();
            _currentUser = user;
            FioTbl.Text = $"Менеджер: {user.FullName}";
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

            // Фильтр по скидке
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

            // Поиск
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

            // Сортировка по цене
            if (_currentSortPrice == "Цена ↑")
                result = result.OrderBy(p => p.Price);
            else if (_currentSortPrice == "Цена ↓")
                result = result.OrderByDescending(p => p.Price);

            // Сортировка по остатку
            if (_currentSortStock == "Остаток ↑")
                result = result.OrderBy(p => p.StockQuantity);
            else if (_currentSortStock == "Остаток ↓")
                result = result.OrderByDescending(p => p.StockQuantity);

            ProductsLv.ItemsSource = result.ToList();
        }

        private void DiscountFilterCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DiscountFilterCmb.SelectedItem is ComboBoxItem item)
            {
                _currentDiscountFilter = item.Content.ToString();
                ApplyFiltersAndSort();
            }
        }

        private void SortPriceCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SortPriceCmb.SelectedItem is ComboBoxItem item)
            {
                _currentSortPrice = item.Content.ToString();
                ApplyFiltersAndSort();
            }
        }

        private void SortStockCmb_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SortStockCmb.SelectedItem is ComboBoxItem item)
            {
                _currentSortStock = item.Content.ToString();
                ApplyFiltersAndSort();
            }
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

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthorizationPage());
        }
    }
}