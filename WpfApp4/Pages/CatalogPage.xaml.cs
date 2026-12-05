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

namespace WpfApp4.Pages
{
    /// <summary>
    /// Логика взаимодействия для CatalogPage.xaml
    /// </summary>
    public partial class CatalogPage : Page
    {
        User user = new User();
        List<Product> products = Core.Context.Product.ToList();
        public CatalogPage(User us)
        {
            InitializeComponent();
            user = us;
            this.DataContext = user;
            ProductList.ItemsSource = products;
            LoadData();
        }
        public CatalogPage()
        {
            InitializeComponent();

            ProductList.ItemsSource = products;
            LoadData();

        }
        

        private void OrdersShowButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrdersPage(user));
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AuthPage());
        }


        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void DiscountComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }
       
        private void RefreshProducts()
        {
            products = Core.Context.Product.ToList();
            UpdateProducts();
        }

        public void LoadData()
        {
            ProductList.ItemsSource = products;
            if (user != null && user.Role != null)
            {
                LogoutButton.Visibility = Visibility.Visible;
                UserNameTextBlock.Visibility = Visibility.Visible;
                if (user.RoleID == 1 || user.RoleID == 2)
                {
                    OrdersShowButton.Visibility = Visibility.Visible;
                    ToolsBorder.Visibility = Visibility.Visible;
                    
                    if (user.RoleID == 1)
                    {
                        AddProduct.Visibility = Visibility.Visible;
                    }
                }
            }
        }
        private void UpdateProducts()
        {
            if (ProductList == null || DiscountComboBox == null || SortComboBox == null)
            {
                return;
            }
            var result = products.AsEnumerable();

            string search = SearchTextBox.Text.Trim().ToLower();
            if (!String.IsNullOrWhiteSpace(search))
            {
                result = result.Where(r => (r.Name ?? "").ToLower().Contains(search) ||
                (r.ProducerName ?? "").ToLower().Contains(search) ||
                (r.SupplierName ?? "").ToLower().Contains(search) ||
                (r.CategoryName ?? "").ToLower().Contains(search) ||
                (r.Description ?? "").ToLower().Contains(search) ||
                (r.ProducerName ?? "").ToLower().Contains(search)
                );
            }
            switch (DiscountComboBox.SelectedIndex)
            {
                case 1:
                    result = result.Where(r => r.Discount >= 0 && r.Discount < 12);
                    break;
                case 2:
                    result = result.Where(r => r.Discount >= 12 && r.Discount < 19);
                    break;
                case 3:
                    result = result.Where(r => r.Discount >= 19);
                    break;
            }
            switch (SortComboBox.SelectedIndex)
            {
                case 1:
                    result = result.OrderBy(r => r.Count);
                    break;
                case 2:
                    result = result.OrderByDescending(r => r.Count);
                    break;
                case 3:
                    result = result.OrderBy(r => r.FinalPriceDecimal);
                    break;
                case 4:
                    result = result.OrderByDescending(r => r.FinalPriceDecimal);
                    break;
                case 5:
                    result = result.OrderBy(r => r.Discount);
                    break;
                case 6:
                    result = result.OrderByDescending(r => r.Discount);
                    break;
            }
            ProductList.ItemsSource = result.ToList();
        }

        private void ProductList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (user == null || user.Role == null || user.RoleID != 1)
            {
                ProductList.SelectedItem = null;
                return;
            }
            if (!(ProductList.SelectedItem is Product prod))
            {
                return;
            }
            ProductList.SelectedItem = null;

            var editWindow = new Windows.ProductEditWindow(prod);
            if (editWindow.ShowDialog() == true)
            {
                RefreshProducts();
            }
        }

        private void AddProduct_Click(object sender, RoutedEventArgs e)
        {
            if (user == null || user.Role == null || user.RoleID != 1)
            {
                return;
            }
            var editWindow = new Windows.ProductEditWindow();
            if (editWindow.ShowDialog() == true)
            {
                RefreshProducts();
            }
        }
    }

}
