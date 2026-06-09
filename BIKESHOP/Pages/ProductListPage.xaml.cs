using BIKESHOP.Model;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Data.Entity;

namespace BIKESHOP.Pages
{
    public partial class ProductListPage : Page
    {
        private Users _currentUser;

        public ProductListPage(Users user)
        {
            InitializeComponent();
            _currentUser = user;

            if (_currentUser != null)
                FioTbl.Text = $"Пользователь: {_currentUser.FullName}";
            else
                FioTbl.Text = "Гость";

            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                var products = ConnectionString.db.Products
                    .Include("Categories")
                    .Include("Manufacturers")
                    .Include("Suppliers")
                    .ToList();

                ProductsLv.ItemsSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthorizationPage());
        }
    }
}