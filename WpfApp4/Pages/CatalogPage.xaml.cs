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

        }

        private void DiscountComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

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
                }
            }
        }
    }
}
