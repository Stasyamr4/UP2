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

namespace WpfApp4.Windows
{
    /// <summary>
    /// Логика взаимодействия для ProductEditWindow.xaml
    /// </summary>
    public partial class ProductEditWindow : Window
    {
        Product product = new Product();
        bool _isNew = false;
        public ProductEditWindow(Product prod)
        {
            InitializeComponent();
            product = prod;
            this.DataContext = product;
            LoadData();
            
        }
        public ProductEditWindow()
        {
            InitializeComponent();
            _isNew = true;
            LoadComboBoxes();
        }
        private void LoadData()
        {
            if (product != null)
            {
                try
                {
                    this.DataContext = product;
                    ProductArticleBox.Text = product.Article;
                    ProductNameBox.Text = product.Name;
                    ProductUnitBox.Text = product.Unit;
                    ProductDiscountBox.Text = product.Discount.ToString();
                    ProductQuantityBox.Text = product.Count.ToString();
                    ProductDescriptionBox.Text = product.Description;
                    ProductPriceBox.Text = product.Price.ToString();
                    LoadComboBoxes();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка {ex.Message}.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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

                if (!_isNew)
                {
                    CategoryComboBox.SelectedValue = product.CategoryID;
                    ProducerComboBox.SelectedValue = product.ProducerID;
                    SupplierComboBox.SelectedValue = product.SupplierID;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка {ex.Message}.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void SelectProductImageButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckAndSaveData()) return;

            try
            {

                if (_isNew)
                {
                    Core.Context.Product.Add(product);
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
                    Core.Context.Product.Remove(product);
                }
                return;
            }
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {

        }
        private bool CheckAndSaveData()
        {
            string priceText = ProductPriceBox.Text.Trim().Replace(".", ",");
            if (String.IsNullOrWhiteSpace(ProductArticleBox.Text) || String.IsNullOrWhiteSpace(ProductNameBox.Text) ||
                String.IsNullOrWhiteSpace(ProductUnitBox.Text) || String.IsNullOrWhiteSpace(ProductDescriptionBox.Text) ||
                !int.TryParse(ProductDiscountBox.Text, out var productDiscount) || !int.TryParse(ProductQuantityBox.Text, out var productQuantity) ||
                !decimal.TryParse(priceText, out var productPrice) || productDiscount < 0 || productDiscount > 100 || productQuantity < 0 || productPrice < 0 ||
                CategoryComboBox.SelectedItem == null || ProducerComboBox.SelectedItem == null ||
                SupplierComboBox.SelectedItem == null)
            {
                MessageBox.Show("Введите корректные значения! Убедитесь, что все поля заполнены, а также числа неотрицательные и целые (кроме цены).", "Ошибка заполнения данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
            product.Name = ProductNameBox.Text;
            product.Description = ProductDescriptionBox.Text;
            product.Article = ProductArticleBox.Text;
            product.Unit = ProductUnitBox.Text;
            product.Price = productPrice;
            product.Discount = productDiscount;
            product.Count = productQuantity;
            product.CategoryID = (int)CategoryComboBox.SelectedValue;
            product.SupplierID = (int)SupplierComboBox.SelectedValue;
            product.ProducerID = (int)ProducerComboBox.SelectedValue;
            return true;
        }

    }
}
