using PR9_WPF;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PR9_WPF
{
    public partial class CartPage : Page
    {
        public CartPage()
        {
            InitializeComponent(); //загружает xaml и связывает с кодом
        }

        //метод при загрузке страницы
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshCart(); //обновление отображения корзины
        }

        // метод обновления содержимого корзины на экране
        private void RefreshCart()
        {
            // создаём список для отображения в ListBox
            // для каждого элемента корзины формируем объект с полями:
            // - Product (сам товар)
            // - Quantity (количество)
            // - Total (итоговая цена = цена × количество)
            var displayItems = Cart.CartItems.Select(i => new {
                i.Product,
                i.Quantity,
                Total = i.Product.Price * i.Quantity
            }).ToList();

            // привязываем список к ListBox (он сам отрисует элементы по DataTemplate из XAML)
            CartList.ItemsSource = displayItems;
            TxtTotal.Text = $"Общая сумма: {Cart.TotalPrice} руб.";
        }


        // обработчик клика по кнопке "Оформить заказ"
        private void BtnCheckout_Click(object sender, RoutedEventArgs e)
        {
            if (Cart.CartItems.Count == 0)
            {
                MessageBox.Show("Корзина пуста!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            // если корзина не пуста — переходим на страницу оформления заказа
            // NavigationService — встроенный сервис навигации для Page
            NavigationService.Navigate(new CheckoutPage());
        }
    }
}
