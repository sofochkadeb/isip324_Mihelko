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

        // метод вызывается при загрузке страницы
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // создаём список для отображения товаров в заказе (как в корзине)
            var displayItems = Cart.CartItems.Select(i => new {
                i.Product,
                i.Quantity,
                Total = i.Product.Price * i.Quantity
            }).ToList();

            // привязываем список к ListBox для отображения сводки заказа
            OrderItemsList.ItemsSource = displayItems;
            TxtTotalPrice.Text = $"Итого к оплате: {Cart.TotalPrice} руб.";
        }


        // обработчик клика по кнопке "Заказать"
        private void BtnPlaceOrder_Click(object sender, RoutedEventArgs e)
        {
            // проверяем, что все поля заполнены
            // string.IsNullOrWhiteSpace проверяет на null, пустую строку и строку из пробелов
            if (string.IsNullOrWhiteSpace(TxtFullName.Text) || string.IsNullOrWhiteSpace(TxtEmail.Text) || string.IsNullOrWhiteSpace(TxtAddress.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                // создаём новый заказ 
                var newOrder = new Orders // создаём объект класса Orders
                {
                    FullName = TxtFullName.Text,
                    Email = TxtEmail.Text,
                    Address = TxtAddress.Text,
                    TotalPrice = Cart.TotalPrice,
                    OrderDate = DateTime.Now
                };

                // добавляем заказ в контекст БД 
                Core.Context.Orders.Add(newOrder);

                // сохраняем изменения в БД выполняется INSERT INTO Orders
                // после этого EF автоматически заполнит newOrder.Id
                Core.Context.SaveChanges();


                // создаём позиции заказа (OrderItems)
                // проходим по всем товарам в корзине
                foreach (var item in Cart.CartItems)
                {
                    var orderItem = new OrderItems // создаём объект позиции заказа
                    {
                        OrderId = newOrder.Id,
                        ProductId = item.Product.Id,
                        Quantity = item.Quantity,
                        Price = item.Product.Price
                    };
                    // добавляем позицию в контекст БД
                    Core.Context.OrderItems.Add(orderItem);
                }
                // сохраняем все позиции в БД выполняется INSERT INTO OrderItems
                Core.Context.SaveChanges();

                // уведомляем пользователя и очищаем корзину
                MessageBox.Show("Заказ успешно оформлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                // очищаем корзину (список товаров)
                Cart.CartItems.Clear();
                // обновляем счётчик в главном окне 
                MainWindow.UpdateCartCount();

                NavigationService.Navigate(new ProductsPage());
            } 
            catch (Exception ex) // если произошла ошибка (например, БД недоступна)
            {
                // показываем пользователю текст ошибки
                MessageBox.Show($"Ошибка при оформлении заказа: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}