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
            MainFrame.Navigate(new ProductsPage()); //показывает 1 страницу
            UpdateCartCount();
        }

        private void BtnProducts_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new ProductsPage()); //переход на товары
        }

        private void BtnCart_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CartPage()); //переход в корзину
        }

        public static void UpdateCartCount() //метод, если главное окно MainWindow, то обновляется текст с подсчетом товаров в корзине
        {
            if (Application.Current.MainWindow is MainWindow mw)
            {
                int count = Cart.CartItems.Sum(i => i.Quantity);
                mw.TxtCartCount.Text = $"В корзине: {count} шт.";
            }
        }
    }
}
