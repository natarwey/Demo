using Demo.Data;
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
using System.Windows.Shapes;

namespace Demo.Windows
{
    /// <summary>
    /// Логика взаимодействия для OrderEditWindow.xaml
    /// </summary>
    public partial class OrderEditWindow : Window
    {
        private order _order;
        private bool _isNew;

        public OrderEditWindow(order order)
        {
            InitializeComponent();
            _order = order ?? new order();
            _isNew = _order.id == 0;

            LoadComboBoxes();
            LoadData();
        }

        private void LoadComboBoxes()
        {
            try
            {
                var statuses = AppData.Context.status.ToList();
                cmbStatus.ItemsSource = statuses;
                cmbStatus.DisplayMemberPath = "title";
                cmbStatus.SelectedValuePath = "id";

                var addresses = AppData.Context.address
                    .Include("city")
                    .Include("street")
                    .ToList();

                var addressList = addresses.Select(a => new
                {
                    Address = a,
                    DisplayText = GetAddressText(a)
                }).ToList();

                cmbAddress.ItemsSource = addressList;
                cmbAddress.DisplayMemberPath = "DisplayText";
                cmbAddress.SelectedValuePath = "Address.id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetAddressText(address addr)
        {
            if (addr == null)
                return "Адрес не указан";

            string city = addr.city?.title ?? "";
            string street = addr.street?.title ?? "";
            string home = addr.home?.ToString() ?? "";

            return $"{city}, {street}, д. {home}".TrimStart(',', ' ');
        }

        private void LoadData()
        {
            if (_order.id > 0)
            {
                // Заполнение полей при редактировании
                if (_order.id_status.HasValue)
                    cmbStatus.SelectedValue = _order.id_status.Value;

                if (_order.id_address.HasValue)
                    cmbAddress.SelectedValue = _order.id_address.Value;

                dpOrderDate.SelectedDate = _order.date_order;
                dpDeliveryDate.SelectedDate = _order.date_delivery;
            }
            else
            {
                dpOrderDate.SelectedDate = DateTime.Today;
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (cmbStatus.SelectedValue == null)
                {
                    MessageBox.Show("Выберите статус заказа", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    cmbStatus.Focus();
                    return;
                }

                if (cmbAddress.SelectedValue == null)
                {
                    MessageBox.Show("Выберите адрес пункта выдачи", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    cmbAddress.Focus();
                    return;
                }

                if (dpOrderDate.SelectedDate == null)
                {
                    MessageBox.Show("Укажите дату заказа", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    dpOrderDate.Focus();
                    return;
                }

                _order.id_status = Convert.ToInt32(cmbStatus.SelectedValue);
                _order.id_address = Convert.ToInt32(cmbAddress.SelectedValue);
                _order.date_order = dpOrderDate.SelectedDate.Value;
                _order.date_delivery = (DateTime)dpDeliveryDate.SelectedDate;

                if (_isNew)
                {
                    AppData.Context.order.Add(_order);
                }

                AppData.Context.SaveChanges();

                MessageBox.Show("Заказ успешно сохранен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                string errorMessage = "Ошибка валидации:\n\n";
                foreach (var entityError in ex.EntityValidationErrors)
                {
                    errorMessage += $"Поле: {entityError.Entry.Entity.GetType().Name}\n";
                    foreach (var error in entityError.ValidationErrors)
                    {
                        errorMessage += $"- {error.ErrorMessage}\n";
                    }
                    errorMessage += "\n";
                }

                MessageBox.Show(errorMessage, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

    }
}
