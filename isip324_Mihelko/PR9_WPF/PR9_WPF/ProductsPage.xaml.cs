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

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            ProductsPanel.Children.Clear();

            // Используем Core.Context, как в методичке
            var products = Core.Context.Products.ToList();
            foreach (var product in products)
            {
                ProductsPanel.Children.Add(CreateProductCard(product));
            }
        }

        private Border CreateProductCard(Products product)
        {
            var border = new Border
            {
                Width = 200,
                Height = 300,
                Margin = new Thickness(10),
                BorderBrush = System.Windows.Media.Brushes.Gray,
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Background = System.Windows.Media.Brushes.White
            };

            var stack = new StackPanel { Margin = new Thickness(10) };

            var image = new Image { Height = 120, Stretch = System.Windows.Media.Stretch.Uniform };
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, product.ImagePath);
            System.Diagnostics.Debug.WriteLine($"Ищем картинку: {fullPath} | Существует: {File.Exists(fullPath)}");
            try
            {
                if (File.Exists(fullPath))
                    image.Source = new BitmapImage(new Uri(fullPath));
                else
                {
                    // Показываем текст вместо картинки, если файл не найден
                    var errorText = new TextBlock
                    {
                        Text = "❌ Нет картинки",
                        Foreground = Brushes.Red,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        Height = 120
                    };
                    stack.Children.Add(errorText);
                }

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка: {ex.Message}");
            }

            var name = new TextBlock { Text = product.Name, FontWeight = FontWeights.Bold, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 5, 0, 5) };
            var price = new TextBlock { Text = $"{product.Price} руб.", Foreground = System.Windows.Media.Brushes.Green, FontSize = 16, Margin = new Thickness(0, 0, 0, 10) };

            var btn = new Button { Content = "Добавить в корзину", Background = System.Windows.Media.Brushes.LightBlue, Padding = new Thickness(5) };
            btn.Click += (s, e) => AddToCart(product);

            stack.Children.Add(image);
            stack.Children.Add(name);
            stack.Children.Add(price);
            stack.Children.Add(btn);
            border.Child = stack;

            return border;
        }

        private void AddToCart(Products product)
        {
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
            MessageBox.Show($"{product.Name} добавлен в корзину!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
