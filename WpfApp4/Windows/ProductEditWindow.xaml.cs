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
using Microsoft.Win32;

namespace WpfApp4.Windows
{
    /// <summary>
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        private Product _product = null;
        private bool _isNew = false;
        private string _selectedImagePath = string.Empty;
        private bool _photoRemoved = false;

        public ProductEditWindow(Product prod)
        {
            InitializeComponent();
            _product = prod;
            LoadData();
            Title = "Редактирование товара";
        }

        public ProductEditWindow()
        {
            InitializeComponent();
            _isNew = true;
            _product = new Product();
            LoadComboBoxes();
            Title = "Добавление товара";
        }

        private void LoadData()
        {
            if (_product != null)
            {
                try
                {
                    this.DataContext = _product;
                    DeleteProductButton.Visibility = Visibility.Visible;

                    ProductArticleBox.Text = _product.Article;
                    ProductNameBox.Text = _product.Name;
                    ProductUnitBox.Text = _product.Unit;
                    ProductDiscountBox.Text = _product.Discount.ToString();
                    ProductQuantityBox.Text = _product.Count.ToString();
                    ProductDescriptionBox.Text = _product.Description;
                    ProductPriceBox.Text = _product.Price.ToString();

                    LoadComboBoxes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void LoadComboBoxes()
        {
            try
            {
                CategoryComboBox.ItemsSource = Core.Context?.Category.ToList();
                ProducerComboBox.ItemsSource = Core.Context?.Producer.ToList();
                SupplierComboBox.ItemsSource = Core.Context?.Supplier.ToList();

                if (!_isNew && _product != null)
                {
                    CategoryComboBox.SelectedValue = _product.CategoryID;
                    ProducerComboBox.SelectedValue = _product.ProducerID;
                    SupplierComboBox.SelectedValue = _product.SupplierID;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SelectProductImageButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Title = "Выберите изображение",
                Filter = "Изображения (*.jpg, *.jpeg, *.png)|*.jpg;*.jpeg;*.png"
            };

            if (dialog.ShowDialog() == true)
            {
                _selectedImagePath = dialog.FileName;
                _photoRemoved = false;

                try
                {
                    var preview = new BitmapImage();
                    preview.BeginInit();
                    preview.CacheOption = BitmapCacheOption.OnLoad;
                    preview.UriSource = new Uri(_selectedImagePath);
                    preview.EndInit();

                    ProductImage.Source = preview;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки файла: {ex.Message}", "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Error);
                    _selectedImagePath = string.Empty;
                }
            }
        }

        private void DeleteOldPhoto()
        {
            if (_product != null && !string.IsNullOrWhiteSpace(_product.Iamge))
            {
                string oldRelative = _product.Iamge.TrimStart('/', '\\');
                string oldFullPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, oldRelative);

                if (!oldRelative.EndsWith("picture.png", StringComparison.OrdinalIgnoreCase) && File.Exists(oldFullPath))
                {
                    File.Delete(oldFullPath);
                }
            }
        }

        private void SaveProductImage()
        {
            if (_photoRemoved)
            {
                DeleteOldPhoto();
                _product.Iamge = null;
                return;
            }

            if (string.IsNullOrWhiteSpace(_selectedImagePath))
            {
                return;
            }

            string imagesFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            Directory.CreateDirectory(imagesFolder);

            string newFileName = $"{Guid.NewGuid()}.png";
            string newFullPath = System.IO.Path.Combine(imagesFolder, newFileName);

            var original = new BitmapImage();
            original.BeginInit();
            original.CacheOption = BitmapCacheOption.OnLoad;
            original.UriSource = new Uri(_selectedImagePath);
            original.EndInit();

            double scaleX = 300.0 / original.PixelWidth;
            double scaleY = 200.0 / original.PixelHeight;
            double scale = Math.Min(1.0, Math.Min(scaleX, scaleY));

            BitmapSource resized = new TransformedBitmap(original, new ScaleTransform(scale, scale));

            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(resized));
            using (var stream = new FileStream(newFullPath, FileMode.Create))
            {
                encoder.Save(stream);
            }

            DeleteOldPhoto();
            _product.Iamge = $"/Images/{newFileName}";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckAndSaveData()) return;

            try
            {
                SaveProductImage();

                if (_isNew)
                {
                    Core.Context.Product.Add(_product);
                }

                Core.Context.SaveChanges();
                MessageBox.Show("Спасибо! Данные успешно сохранены в базе.", "Удачное сохранение данных", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}. Устраните ее и попробуйте еще раз.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                if (_isNew)
                {
                    Core.Context.Product.Remove(_product);
                }
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            _photoRemoved = true;
            _selectedImagePath = null;
            ProductImage.Source = new BitmapImage(new Uri("pack://application:,,,/Images/picture.png"));
        }

        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (Core.Context.ProductOrder.Any(op => op.ProductID == _product.ID))
            {
                MessageBox.Show("Нельзя удалить товар, который находится в заказе(ах).", "Запрет удаления товара", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var confirm = MessageBox.Show("Вы уверены, что хотите удалить товар?", "Запрос подтверждения", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (confirm != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                Core.Context.Product.Remove(_product);
                Core.Context.SaveChanges();
                DeleteOldPhoto();
                MessageBox.Show("Товар успешно удален.", "Успешное удаление", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при удалении товара: {ex.Message}", "Ошибка при удалении", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool CheckAndSaveData()
        {
            string priceText = ProductPriceBox.Text.Trim().Replace(".", ",");
            if (string.IsNullOrWhiteSpace(ProductArticleBox.Text) ||
                string.IsNullOrWhiteSpace(ProductNameBox.Text) ||
                string.IsNullOrWhiteSpace(ProductUnitBox.Text) ||
                string.IsNullOrWhiteSpace(ProductDescriptionBox.Text) ||
                !int.TryParse(ProductDiscountBox.Text, out var productDiscount) ||
                !int.TryParse(ProductQuantityBox.Text, out var productQuantity) ||
                !decimal.TryParse(priceText, out var productPrice) ||
                productDiscount < 0 || productDiscount > 100 ||
                productQuantity < 0 || productPrice < 0 ||
                CategoryComboBox.SelectedItem == null ||
                ProducerComboBox.SelectedItem == null ||
                SupplierComboBox.SelectedItem == null)
            {
                MessageBox.Show("Введите корректные значения! Убедитесь, что все поля заполнены, а также числа неотрицательные и целые (кроме цены).", "Ошибка заполнения данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            _product.Name = ProductNameBox.Text;
            _product.Description = ProductDescriptionBox.Text;
            _product.Article = ProductArticleBox.Text;
            _product.Unit = ProductUnitBox.Text;
            _product.Price = productPrice;
            _product.Discount = productDiscount;
            _product.Count = productQuantity;
            _product.CategoryID = (int)CategoryComboBox.SelectedValue;
            _product.SupplierID = (int)SupplierComboBox.SelectedValue;
            _product.ProducerID = (int)ProducerComboBox.SelectedValue;
            return true;
        }

        private void EditProductBackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (DialogResult == true)
            {
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите вернуться назад без сохранения изменений?", "Подтверждение выхода", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
            {
                e.Cancel = true;
            }
        }
    }
}