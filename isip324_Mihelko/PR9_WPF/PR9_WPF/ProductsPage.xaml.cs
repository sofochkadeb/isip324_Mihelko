using PR9_WPF;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace PR9_WPF
{
    public partial class ProductsPage : Page
    {
        public ProductsPage()
        {
            InitializeComponent();
        }
        // метод вызывается, когда страница загружена и отображена
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            var products = Core.Context.Products.ToList();
            ProductsList.ItemsSource = products;
        }

        // Загрузка картинки при отображении элемента Image
        private void Image_Loaded(object sender, RoutedEventArgs e)
        {
            // sender - это элемент Image, который только что отобразился
            var image = sender as Image;

            // в Tag сохранили путь из БД через Tag="{Binding ImagePath}"
            string relativePath = image?.Tag as string;

            if (string.IsNullOrEmpty(relativePath))
                return;

            // Формируем полный путь
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);

            // Проверяем и загружаем
            if (File.Exists(fullPath))
            {
                image.Source = new BitmapImage(new Uri(fullPath));
            }
            else
            {
                // Если файла нет — можно оставить пусто или поставить заглушку
                image.Source = null;
            }
        }

        //добавление товара в корзину
        private void AddToCart_Click(object sender, RoutedEventArgs e)
        {
            var product = (sender as Button).Tag as Products;

            if (product == null) return;

            var existing = Cart.CartItems.FirstOrDefault(i => i.Product.Id == product.Id);

            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                Cart.CartItems.Add(new CartItem { Product = product, Quantity = 1 });
            }

            MainWindow.UpdateCartCount();

            MessageBox.Show(
                $"{product.Name} добавлен в корзину!",
                "Успех",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }

    }
}
