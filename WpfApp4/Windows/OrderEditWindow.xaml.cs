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
    /// Логика взаимодействия для OrderEditWindow.xaml
    /// </summary>
    public partial class OrderEditWindow : Window
    {
        private Order _order = null;
        private bool _isNew = false;
        private List<ProductOrder> _parsedProducts = new List<ProductOrder>();

        public OrderEditWindow(Order selectedOrder)
        {
            InitializeComponent();
            _order = selectedOrder;
            LoadData();
            Title = "Редактирование заказа";
        }

        public OrderEditWindow()
        {
            InitializeComponent();
            _isNew = true;
            _order = new Order();
            LoadData();
            Title = "Создание заказа";
        }

        private void EditOrderBackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (DialogResult == true)
            {
                return;
            }
            var result = MessageBox.Show("Вы уверены, что хотите вернуться назад без сохранения изменений?",
                "Подтверждение выхода", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
            {
                e.Cancel = true;
            }
        }

        private void LoadComboBoxes()
        {
            try
            {
                OrderStatusCombo.ItemsSource = Core.Context?.Status.ToList();
                OrderPUPCombo.ItemsSource = Core.Context?.Address.ToList();
                OrderUserCombo.ItemsSource = Core.Context?.User.ToList();

                if (!_isNew)
                {
                    OrderStatusCombo.SelectedValue = _order.StatusID;
                    OrderPUPCombo.SelectedValue = _order.AddressID;
                    OrderUserCombo.SelectedValue = _order.UserID;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadData()
        {
            LoadComboBoxes();
            if (_isNew)
            {
                return;
            }

            OrderIDBlock.Visibility = Visibility.Visible;
            this.DataContext = _order;
            DeleteOrderButton.Visibility = Visibility.Visible;

            OrderArticleBox.Text = _order.OrderArticle;
            OrderDateBox.Text = _order.DateOrder.ToShortDateString();
            if (_order.DateDelivery != null)
            {
                OrderDeliveryDateBox.Text = _order.DateDelivery.ToShortDateString();
            }
            OrderCodeBox.Text = _order.Code.ToString();
        }

        private bool CheckAndSaveData()
        {
            if (string.IsNullOrWhiteSpace(OrderDateBox.Text) ||
                string.IsNullOrWhiteSpace(OrderArticleBox.Text) ||
                string.IsNullOrWhiteSpace(OrderCodeBox.Text) ||
                OrderPUPCombo.SelectedItem == null ||
                OrderStatusCombo.SelectedItem == null ||
                OrderUserCombo.SelectedItem == null)
            {
                MessageBox.Show("Введите корректные значения и убедитесь, что строки не пустые (кроме даты доставки)",
                    "Ошибка валидации данных", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!DateTime.TryParse(OrderDateBox.Text, out DateTime orderDate))
            {
                MessageBox.Show("Ошибка преобразования даты заказа.", "Ошибка преобразования данных", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            DateTime? orderDeliveryDate = null;
            if (!string.IsNullOrWhiteSpace(OrderDeliveryDateBox.Text))
            {
                if (!DateTime.TryParse(OrderDeliveryDateBox.Text, out DateTime parsedDelivery))
                {
                    MessageBox.Show("Ошибка преобразования даты доставки.", "Ошибка преобразования данных", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                if (parsedDelivery < orderDate)
                {
                    MessageBox.Show("Ошибка введенных дат. Дата доставки не может быть раньше даты заказа.",
                        "Ошибка преобразования данных", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                orderDeliveryDate = parsedDelivery;
            }

            // Разбор строки артикула заказа формата: "A112T34, 4, B223C45, 2"
            string[] parts = OrderArticleBox.Text
                .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(p => p.Trim())
                .ToArray();

            if (parts.Length == 0 || parts.Length % 2 != 0)
            {
                MessageBox.Show("Ошибка! Пар должно быть четное количество! Формат ввода: артикул товара, количество. Пример: A112T34, 4",
                    "Ошибка валидации артикула", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            var tempProducts = new List<ProductOrder>();
            for (int i = 0; i < parts.Length; i += 2)
            {
                string cleanArticle = parts[i].Trim();
                var product = Core.Context.Product
                    .AsEnumerable()
                    .FirstOrDefault(p => !string.IsNullOrWhiteSpace(p.Article) &&
                                         p.Article.Trim().Equals(cleanArticle, StringComparison.OrdinalIgnoreCase));
                if (product == null)
                {
                    MessageBox.Show($"Товар с артикулом: {cleanArticle} не найден в базе данных",
                        "Ошибка поиска товара", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
                if (!int.TryParse(parts[i + 1], out int count) || count <= 0)
                {
                    MessageBox.Show("Ошибка преобразования количества! Проверьте введенные значения.",
                        "Ошибка преобразования количества товара", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }

                tempProducts.Add(new ProductOrder
                {
                    ProductID = product.ID,
                    Product = product,
                    Count = count
                });
            }
            if (orderDeliveryDate.HasValue)
            {
                _order.DateDelivery = orderDeliveryDate.Value;
            }

            if (!int.TryParse(OrderCodeBox.Text.Trim(), out int code))
            {
                MessageBox.Show("Введите корректный числовой код получения заказа.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            _order.DateOrder = orderDate;
            _order.StatusID = (int)OrderStatusCombo.SelectedValue;
            _order.AddressID = (int)OrderPUPCombo.SelectedValue;
            _parsedProducts = tempProducts;
            _order.Code = code;
            _order.UserID = (int)OrderUserCombo.SelectedValue;
            return true;
        }

        private void OrderSaveChangesButton_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckAndSaveData()) return;

            try
            {
                if (_isNew)
                {
                    Core.Context.Order.Add(_order);
                }
                else
                {
                    // Удаляем старые позиции заказа из Product_Order перед записью обновлённых
                    var oldItems = Core.Context.ProductOrder.Where(o => o.OrderID == _order.ID).ToList();
                    foreach (var item in oldItems)
                    {
                        Core.Context.ProductOrder.Remove(item);
                    }
                }

                foreach (var newItem in _parsedProducts)
                {
                    _order.ProductOrder.Add(newItem);
                }

                Core.Context.SaveChanges();
                MessageBox.Show("Успешное сохранение данных!", "Успешное сохранение данных", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}", "Ошибка сохранения данных", MessageBoxButton.OK, MessageBoxImage.Error);
                if (_isNew)
                {
                    Core.Context.Order.Remove(_order);
                }
            }
        }

        private void DeleteOrderButton_Click(object sender, RoutedEventArgs e)
        {
            var ans = MessageBox.Show($"Вы действительно хотите удалить заказ с ID {_order.ID}?",
                "Запрос подтверждения удаления заказа", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (ans != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                // Сначала удаляем все позиции этого заказа из связующей таблицы Product_Order
                var ordInProductOrder = Core.Context.ProductOrder.Where(op => op.OrderID == _order.ID).ToList();
                foreach (var item in ordInProductOrder)
                {
                    Core.Context.ProductOrder.Remove(item);
                }

                Core.Context.Order.Remove(_order);
                Core.Context.SaveChanges();
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления заказа: {ex.Message}", "Ошибка удаления заказа", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}