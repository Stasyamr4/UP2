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
        Product product = null;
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
        }
        private void LoadData()
        {
            if (product != null)
            {
                this.DataContext = product;
                ProductArticleBox.Text = product.Article;
                ProductNameBox.Text = product.Name;
                ProductUnitBox.Text = product.Unit;
                ProductDiscountBox.Text = product.Discount.ToString();
                ProductQuantityBox.Text = product.Count.ToString();
                ProductDescriptionBox.Text = product.Description;
                ProductPriceBox.Text = product.Price.ToString();
                try
                {
                    CategoryComboBox.ItemsSource = Core.Context?.Category.ToList();
                    CategoryComboBox.SelectedIndex = product.CategoryID;
                    ManufacturerComboBox.ItemsSource = Core.Context?.Producer.ToList();
                    ManufacturerComboBox.SelectedIndex = product.ProducerID;
                    SupplierComboBox.ItemsSource = Core.Context?.Supplier.ToList();
                    SupplierComboBox.SelectedIndex = product.SupplierID;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка {ex.Message}.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void SelectProductImageButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
