using Demo.Data;
using Demo.Windows;
using System;
using System.Collections.Generic;
using System.IO;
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
    /// Логика взаимодействия для ProductListPage.xaml
    /// </summary>
    public partial class ProductListPage : Page
    {
        private List<product> _products;
        private string _currentSort = "";

        public ProductListPage()
        {
            InitializeComponent();
            LoadData();
            LoadSales();

            if (AppData.IsAdmin || AppData.IsManager)
            {
                cmbSale.Visibility = Visibility.Visible;
                cmbSort.Visibility = Visibility.Visible;
                txtSearch.Visibility = Visibility.Visible;

                if (AppData.IsAdmin)
                {
                    btnAddProduct.Visibility = Visibility.Visible;
                    btnDeleteProduct.Visibility = Visibility.Visible;
                }
            }
            else
            {
                cmbSale.Visibility = Visibility.Collapsed;
                cmbSort.Visibility = Visibility.Collapsed;
                txtSearch.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadSales()
        {
            cmbSale.SelectedIndex = 0;
        }

        private void LoadData()
        {
            try
            {
                _products = AppData.Context.product
                    .Include("category")
                    .Include("manufacturer")
                    .Include("supplier")
                    .Include("unit")
                    .ToList();
                ApplyFiltersAndSort();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFiltersAndSort()
        {
            if (_products == null)
            {
                lstProducts.ItemsSource = new List<object>();
                return;
            }

            var query = _products.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                string search = txtSearch.Text.ToLower();
                query = query.Where(p =>
                    (p.title != null && p.title.ToLower().Contains(search)) ||
                    (p.description != null && p.description.ToLower().Contains(search)) ||
                    (p.article != null && p.article.ToLower().Contains(search)));
            }

            // Фильтрация
            if (cmbSale.SelectedItem is ComboBoxItem saleItem)
            {
                string sale = saleItem.Tag?.ToString() ?? "all";

                switch (sale)
                {
                    case "0-10":
                        query = query.Where(p => (p.sale ?? 0) >= 0 && (p.sale ?? 0) <= 10);
                        break;
                    case "11-14":
                        query = query.Where(p => (p.sale ?? 0) >= 11 && (p.sale ?? 0) <= 14);
                        break;
                    case "15+":
                        query = query.Where(p => (p.sale ?? 0) >= 15);
                        break;
                }
            }

            // Сортировка
            if (!string.IsNullOrEmpty(_currentSort))
            {
                switch (_currentSort)
                {
                    case "price_asc":
                        query = query.OrderBy(p => p.price);
                        break;
                    case "price_desc":
                        query = query.OrderByDescending(p => p.price);
                        break;
                    case "quantity_asc":
                        query = query.OrderBy(p => p.quantity);
                        break;
                    case "quantity_desc":
                        query = query.OrderByDescending(p => p.quantity);
                        break;    
                }
            }

            // Преобразование в отображаемый формат
            var displayProducts = query.Select(p => new
            {
                Product = p,
                Title = p.title ?? "Без названия",
                Description = p.description ?? "Нет описания",
                CategoryTitle = p.category?.title ?? "Без категории",
                ManufacturerTitle = p.manufacturer?.title ?? "Без производителя",
                SupplierTitle = p.supplier?.title ?? "Без поставщика",
                UnitTitle = p.unit?.title ?? "шт.",
                Price = p.price,
                FinalPrice = (p.sale ?? 0) > 0 ? p.price * (1 - (decimal)(p.sale ?? 0) / 100m) : p.price,
                Sale = p.sale ?? 0,
                Quantity = p.quantity ?? 0,
                Photo = GetPhotoPath(p.photo),
                BackgroundColor = GetBackgroundColor(p.sale, p.quantity),
                OldPriceVisibility = (p.sale ?? 0) > 0 ? Visibility.Visible : Visibility.Collapsed
            }).ToList();

            lstProducts.ItemsSource = displayProducts;
        }

        private string GetPhotoPath(string photo)
        {
            if (string.IsNullOrWhiteSpace(photo))
                return "/Resources/picture.png";

            try
            {
                string fileName = CleanFileName(photo);

                if (string.IsNullOrEmpty(fileName))
                    return "/Resources/picture.png";

                string photoPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductPhotos", fileName);
                if (File.Exists(photoPath))
                {
                    return new Uri(photoPath).AbsoluteUri;
                }

                string resourcePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", fileName);
                if (File.Exists(resourcePath))
                {
                    return new Uri(resourcePath).AbsoluteUri;
                }
            }
            catch { /* Игнорирование ошибки */ }

            return "/Resources/picture.png";
        }

        private string CleanFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return null;

            try
            {
                foreach (char c in System.IO.Path.GetInvalidFileNameChars())
                {
                    fileName = fileName.Replace(c.ToString(), "");
                }

                fileName = System.IO.Path.GetFileName(fileName);

                return string.IsNullOrWhiteSpace(fileName) ? null : fileName;
            }
            catch
            {
                return null;
            }
        }

        private SolidColorBrush GetBackgroundColor(int? sale, int? quantity)
        {
            if (quantity == 0)
                return new SolidColorBrush(Colors.Gray);
            if ((sale ?? 0) > 15)
                return (SolidColorBrush)new BrushConverter().ConvertFromString("#008080");
            return new SolidColorBrush(Colors.White);
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFiltersAndSort();
        }

        private void CmbSale_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFiltersAndSort();
        }

        private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbSort.SelectedItem is ComboBoxItem item)
                _currentSort = item.Tag?.ToString() ?? "";
            ApplyFiltersAndSort();
        }

        private void BtnAddProduct_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new ProductEditWindow(null);
            if (editWindow.ShowDialog() == true)
                LoadData();
        }

        private void LstProducts_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (lstProducts.SelectedItem != null)
            {
                var selected = lstProducts.SelectedItem as dynamic;
                if (selected != null)
                {
                    var product = selected.Product as product;
                    if (product != null)
                    {
                        if (AppData.IsAdmin)
                        {
                            var editWindow = new ProductEditWindow(product);
                            if (editWindow.ShowDialog() == true)
                                LoadData();
                        }
                        else
                        {
                            MessageBox.Show("Только администратор может редактировать товары", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                }
            }
        }

        private void BtnDeleteProduct_Click(object sender, RoutedEventArgs e)
        {
            if (lstProducts.SelectedItem == null)
            {
                MessageBox.Show("Выберите товар для удаления", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                var selected = lstProducts.SelectedItem as dynamic;
                if (selected == null) return;

                var product = selected.Product as product;
                if (product == null) return;

                // Проверка наличия товара в заказах
                bool hasOrders = AppData.Context.orderproduct.Any(oi => oi.id_product == product.id);

                if (hasOrders)
                {
                    MessageBox.Show("Невозможно удалить товар, так как он присутствует в заказах",
                        "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                var result = MessageBox.Show(
                    $"Вы уверены, что хотите удалить товар \"{product.title}\"?", "Подтверждение удаления",
                    MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    if (!string.IsNullOrWhiteSpace(product.photo) && File.Exists(product.photo))
                    {
                        try
                        {
                            File.Delete(product.photo);
                        }
                        catch { /* Игнорирование ошибки удаления файла */ }
                    }

                    AppData.Context.product.Remove(product);
                    AppData.Context.SaveChanges();

                    MessageBox.Show("Товар успешно удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления товара: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}
