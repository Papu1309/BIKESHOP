using BIKESHOP.Model;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BIKESHOP.Pages
{
    public partial class OrdersListPage : Page
    {
        private Users _currentUser;

        public OrdersListPage(Users user)
        {
            InitializeComponent();
            _currentUser = user;

            if (_currentUser != null)
            {
                string role = _currentUser.RoleID == 1 ? "Администратор" : "Менеджер";
                FioTbl.Text = $"{role}: {_currentUser.FullName}";
            }

            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                var orders = ConnectionString.db.Orders.ToList();
                OrdersLv.ItemsSource = orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}");
            }
        }

        private void BackBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentUser.RoleID == 1)
                NavigationService.Navigate(new ProductListAdminPage(_currentUser));
            else
                NavigationService.Navigate(new ProductListManagerPage(_currentUser));
        }

        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthorizationPage());
        }
    }
}