using PR9_WPF;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PR9_WPF
{
    public partial class CheckoutPage : Page
    {
        public CheckoutPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            var displayItems = Cart.CartItems.Select(i => new {
                i.Product,
                i.Quantity,
                Total = i.Product.Price * i.Quantity
            }).ToList();

            OrderItemsList.ItemsSource = displayItems;
            TxtTotalPrice.Text = $"Итого к оплате: {Cart.TotalPrice} руб.";
        }

        private void BtnPlaceOrder_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtFullName.Text) || string.IsNullOrWhiteSpace(TxtEmail.Text) || string.IsNullOrWhiteSpace(TxtAddress.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // Используем Core.Context
                var newOrder = new Orders
                {
                    FullName = TxtFullName.Text,
                    Email = TxtEmail.Text,
                    Address = TxtAddress.Text,
                    TotalPrice = Cart.TotalPrice,
                    OrderDate = DateTime.Now
                };
                Core.Context.Orders.Add(newOrder);
                Core.Context.SaveChanges();

                foreach (var item in Cart.CartItems)
                {
                    var orderItem = new OrderItems
                    {
                        OrderId = newOrder.Id,
                        ProductId = item.Product.Id,
                        Quantity = item.Quantity,
                        Price = item.Product.Price
                    };
                    Core.Context.OrderItems.Add(orderItem);
                }
                Core.Context.SaveChanges();

                MessageBox.Show("Заказ успешно оформлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                Cart.CartItems.Clear();
                MainWindow.UpdateCartCount();

                NavigationService.Navigate(new ProductsPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}