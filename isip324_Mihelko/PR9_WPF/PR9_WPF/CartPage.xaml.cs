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
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshCart();
        }

        private void RefreshCart()
        {
            var displayItems = Cart.CartItems.Select(i => new {
                i.Product,
                i.Quantity,
                Total = i.Product.Price * i.Quantity
            }).ToList();

            CartList.ItemsSource = displayItems;
            TxtTotal.Text = $"Общая сумма: {Cart.TotalPrice} руб.";
        }

        private void BtnCheckout_Click(object sender, RoutedEventArgs e)
        {
            if (Cart.CartItems.Count == 0)
            {
                MessageBox.Show("Корзина пуста!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NavigationService.Navigate(new CheckoutPage());
        }
    }
}
