using BIKESHOP.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BIKESHOP.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthorizationPage.xaml
    /// </summary>
    public partial class AuthorizationPage : Page
    {
        public AuthorizationPage()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            string login = loginTb.Text.Trim();
            string password = passwordPb.Password.Trim();

            var user = ConnectionString.db.Users
                .FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user != null)
            {
                switch (user.RoleID)
                {
                    case 1: // Administrator
                        NavigationService.Navigate(new ProductListAdminPage(user));
                        break;
                    case 2: // Manager
                        NavigationService.Navigate(new ProductListManagerPage(user));
                        break;
                    case 3: // AuthorizedClient
                        NavigationService.Navigate(new ProductListPage(user));
                        break;
                    default:
                        NavigationService.Navigate(new ProductListPage(null));
                        break;
                }
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void GuestBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductListPage(null));
        }
    }
}
