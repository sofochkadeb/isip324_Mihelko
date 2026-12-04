using PR9_WPF;
using System.Linq;
using System.Windows;

namespace PR9_WPF
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new ProductsPage());
            UpdateCartCount();
        }

        private void BtnProducts_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProductsPage());
        }

        private void BtnCart_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CartPage());
        }

        public static void UpdateCartCount()
        {
            if (Application.Current.MainWindow is MainWindow mw)
            {
                int count = Cart.CartItems.Sum(i => i.Quantity);
                mw.TxtCartCount.Text = $"В корзине: {count} шт.";
            }
        }
    }
}
