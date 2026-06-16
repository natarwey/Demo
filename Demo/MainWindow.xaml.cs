using Demo.Data;
using Demo.Pages;
using Demo.Windows;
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

namespace Demo
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            UpdateUserInfo();

            if (AppData.IsAdmin || AppData.IsManager)
            {
                btnOrders.Visibility = Visibility.Visible;
            }

            MainFrame.Navigate(new ProductListPage());
        }

        private void UpdateUserInfo()
        {
            if (AppData.CurrentUser != null)
                txtUserInfo.Text = AppData.CurrentUser.name;
            else
                txtUserInfo.Text = "Гость";
        }

        private void BtnProducts_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProductListPage());
        }

        private void BtnOrders_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new OrderListPage());
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            AppData.CurrentUser = null;
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            Close();
        }

    }
}
