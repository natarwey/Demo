using Demo.Data;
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

namespace Demo.Pages
{
    /// <summary>
    /// Логика взаимодействия для OrderListPage.xaml
    /// </summary>
    public partial class OrderListPage : Page
    {
        private List<order> _orders;

        public OrderListPage()
        {
            InitializeComponent();
            LoadData();

            if (AppData.IsAdmin)
            {
                btnAddOrder.Visibility = Visibility.Visible;
                btnDeleteOrder.Visibility = Visibility.Visible;
            }
        }

        private void LoadData()
        {
            try
            {
                _orders = AppData.Context.order
                    .Include("status")
                    .Include("address")
                    .Include("address.city")
                    .Include("address.street")
                    .ToList();

                var displayOrders = _orders.Select(o => new
                {
                    Order = o,
                    Id = o.id,
                    StatusTitle = o.status?.title ?? "Без статуса",
                    Address = GetFullAddress(o.address),
                    OrderDate = o.date_order,
                    DeliveryDate = o.date_delivery
                }).ToList();

                lstOrders.ItemsSource = displayOrders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetFullAddress(address addr)
        {
            if (addr == null)
                return "Адрес не указан";

            string city = addr.city?.title ?? "";
            string street = addr.street?.title ?? "";
            string home = addr.home?.ToString() ?? "";

            return $"{city}, {street}, д. {home}".TrimStart(',', ' ');
        }

        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new OrderEditWindow(null);
            if (editWindow.ShowDialog() == true)
                LoadData();
        }

        private void BtnDeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (lstOrders.SelectedItem == null)
            {
                MessageBox.Show("Выберите заказ для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var selected = lstOrders.SelectedItem as dynamic;
                if (selected == null) return;

                var order = selected.Order as order;
                if (order == null) return;

                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить заказ №{order.id}?", "Подтверждение удаления",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // Удаление товаров в заказе
                    var orderItems = AppData.Context.orderproduct.Where(oi => oi.id_order == order.id).ToList();
                    foreach (var item in orderItems)
                    {
                        AppData.Context.orderproduct.Remove(item);
                    }

                    AppData.Context.order.Remove(order);
                    AppData.Context.SaveChanges();

                    MessageBox.Show("Заказ успешно удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LstOrders_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (lstOrders.SelectedItem != null)
            {
                var selected = lstOrders.SelectedItem as dynamic;
                if (selected != null)
                {
                    var order = selected.Order as order;
                    if (order != null)
                    {
                        if (AppData.IsAdmin)
                        {
                            var editWindow = new OrderEditWindow(order);
                            if (editWindow.ShowDialog() == true)
                                LoadData();
                        }
                        else
                        {
                            MessageBox.Show("Только администратор может редактировать заказы", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                }
            }
        }

    }
}
