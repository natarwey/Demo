using Demo.Data;
using Microsoft.Win32;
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
using System.Windows.Shapes;
using Path = System.IO.Path;

namespace Demo.Windows
{
    /// <summary>
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        private product _product;
        private string _photoPath = "";
        private string _oldPhotoPath = "";

        public ProductEditWindow(product product)
        {
            InitializeComponent();
            _product = product ?? new product();

            if (_product.id > 0)
                _oldPhotoPath = _product.photo;

            LoadComboBoxes();
            LoadData();
        }

        private void LoadComboBoxes()
        {
            try
            {
                var categories = AppData.Context.category.ToList();
                cmbCategory.ItemsSource = categories;
                cmbCategory.DisplayMemberPath = "title";
                cmbCategory.SelectedValuePath = "id";

                var manufacturers = AppData.Context.manufacturer.ToList();
                cmbManufacturer.ItemsSource = manufacturers;
                cmbManufacturer.DisplayMemberPath = "title";
                cmbManufacturer.SelectedValuePath = "id";

                var suppliers = AppData.Context.supplier.ToList();
                cmbSupplier.ItemsSource = suppliers;
                cmbSupplier.DisplayMemberPath = "title";
                cmbSupplier.SelectedValuePath = "id";

                var units = AppData.Context.unit.ToList();
                cmbUnit.ItemsSource = units;
                cmbUnit.DisplayMemberPath = "title";
                cmbUnit.SelectedValuePath = "id";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки справочников: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            if (_product.id > 0)
            {
                txtArticle.Text = _product.article ?? "";
                txtTitle.Text = _product.title;
                txtDescription.Text = _product.description;
                txtPrice.Text = _product.price.ToString();
                txtQuantity.Text = _product.quantity.ToString();
                txtSale.Text = (_product.sale ?? 0).ToString();

                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    if (_product.id_category.HasValue)
                        cmbCategory.SelectedValue = _product.id_category.Value;

                    if (_product.id_manufacturer.HasValue)
                        cmbManufacturer.SelectedValue = _product.id_manufacturer.Value;

                    if (_product.id_supplier.HasValue)
                        cmbSupplier.SelectedValue = _product.id_supplier.Value;

                    if (_product.id_unit.HasValue)
                        cmbUnit.SelectedValue = _product.id_unit.Value;
                });

                LoadProductPhoto();
            }
            else
            {
                LoadPlaceholderImage();
            }
        }

        private void LoadProductPhoto()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(_product.photo))
                {
                    string fileName = CleanFileName(_product.photo);

                    if (string.IsNullOrEmpty(fileName))
                    {
                        LoadPlaceholderImage();
                        return;
                    }

                    string photoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductPhotos", fileName);

                    if (File.Exists(photoPath))
                    {
                        imgPhoto.Source = new BitmapImage(new Uri(photoPath));
                        _photoPath = fileName;
                        return;
                    }

                    string resourcesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", fileName);
                    if (File.Exists(resourcesPath))
                    {
                        imgPhoto.Source = new BitmapImage(new Uri(resourcesPath));
                        _photoPath = fileName;
                        return;
                    }
                }
            }
            catch { /* Игнорирование ошибки */ }

            LoadPlaceholderImage();
        }

        // Очищение имени файла
        private string CleanFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return null;

            foreach (char c in Path.GetInvalidFileNameChars())
            {
                fileName = fileName.Replace(c.ToString(), "");
            }

            fileName = Path.GetFileName(fileName);

            return string.IsNullOrWhiteSpace(fileName) ? null : fileName;
        }

        private void LoadPlaceholderImage()
        {
            imgPhoto.Source = new BitmapImage(
                new Uri("/Resources/picture.png", UriKind.RelativeOrAbsolute));
        }

        private void PhotoBorder_MouseDown(object sender, MouseButtonEventArgs e)
        {
            BtnSelectPhoto_Click(null, null);
        }

        private void BtnSelectPhoto_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "Выберите изображение товара"
            };

            if (dialog.ShowDialog() == true)
            {
                try
                {
                    string fileName = Path.GetFileName(dialog.FileName);

                    fileName = CleanFileName(fileName);

                    if (string.IsNullOrEmpty(fileName))
                    {
                        MessageBox.Show("Недопустимое имя файла", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    string resourcesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources");
                    string newPath = Path.Combine(resourcesFolder, fileName);

                    Directory.CreateDirectory(resourcesFolder);
                    File.Copy(dialog.FileName, newPath, true);

                    _photoPath = fileName;

                    imgPhoto.Source = new BitmapImage(new Uri(newPath));
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки фото: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void TxtNumber_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsNumberOrDot(e.Text);
        }

        private bool IsNumberOrDot(string text)
        {
            return text.All(c => char.IsDigit(c) || c == '.' || c == ',');
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtArticle.Text))
                {
                    MessageBox.Show("Введите артикул товара", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtArticle.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    MessageBox.Show("Введите наименование товара", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtTitle.Focus();
                    return;
                }

                if (!decimal.TryParse(txtPrice.Text.Replace('.', ','), out decimal price))
                {
                    MessageBox.Show("Введите корректную цену", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtPrice.Focus();
                    return;
                }

                if (price < 0)
                {
                    MessageBox.Show("Цена не может быть отрицательной", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtPrice.Focus();
                    return;
                }

                if (!int.TryParse(txtQuantity.Text, out int quantity))
                {
                    MessageBox.Show("Введите корректное количество", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtQuantity.Focus();
                    return;
                }

                if (quantity < 0)
                {
                    MessageBox.Show("Количество не может быть отрицательным", "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtQuantity.Focus();
                    return;
                }

                if (!int.TryParse(txtSale.Text, out int sale))
                {
                    sale = 0;
                }

                _product.article = txtArticle.Text.Trim();
                _product.title = txtTitle.Text.Trim();
                _product.description = txtDescription.Text.Trim();
                _product.price = price;
                _product.quantity = quantity;
                _product.sale = sale;

                if (cmbCategory.SelectedValue != null)
                    _product.id_category = Convert.ToInt32(cmbCategory.SelectedValue);

                if (cmbManufacturer.SelectedValue != null)
                    _product.id_manufacturer = Convert.ToInt32(cmbManufacturer.SelectedValue);

                if (cmbSupplier.SelectedValue != null)
                    _product.id_supplier = Convert.ToInt32(cmbSupplier.SelectedValue);

                if (cmbUnit.SelectedValue != null)
                    _product.id_unit = Convert.ToInt32(cmbUnit.SelectedValue);

                _product.photo = _photoPath;

                if (_product.id == 0)
                {
                    AppData.Context.product.Add(_product);
                }

                AppData.Context.SaveChanges();

                // Удаление старого фото если было заменено
                if (!string.IsNullOrEmpty(_oldPhotoPath) && _oldPhotoPath != _photoPath)
                {
                    try
                    {
                        string oldPhotoFullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductPhotos", _oldPhotoPath);

                        if (File.Exists(oldPhotoFullPath))
                        {
                            File.Delete(oldPhotoFullPath);
                        }

                        string oldPhotoResourcesPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", _oldPhotoPath);
                        if (File.Exists(oldPhotoResourcesPath))
                        {
                            File.Delete(oldPhotoResourcesPath);
                        }
                    }
                    catch { /* Игнорирование ошибки удаления */ }
                }

                MessageBox.Show("Товар успешно сохранен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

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
                MessageBox.Show($"Ошибка сохранения: {ex.Message}\n\n" +
                    $"Проверьте, что все обязательные поля заполнены корректно.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

    }
}
