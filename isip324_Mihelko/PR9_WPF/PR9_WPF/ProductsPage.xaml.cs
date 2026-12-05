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
            LoadProducts(); // загружаем товары из БД
        }

        private void LoadProducts() //метод загрузки товаров из бд
        {
            ProductsPanel.Children.Clear(); //очистка панели
            var products = Core.Context.Products.ToList(); //запрос к бд через EF в виде списка
            foreach (var product in products) //проходимся по списку
            {
                ProductsPanel.Children.Add(CreateProductCard(product)); //добавление карточки визуально
            }
        }

        // метод создаёт карточку товара рамку с картинкой, названием, ценой и кнопкой
        private Border CreateProductCard(Products product)
        {
            var border = new Border //контейнер с границей и скруглёнными углами
            {
                Width = 200,
                Height = 300,
                Margin = new Thickness(10),
                BorderBrush = System.Windows.Media.Brushes.Gray, //цвет границы
                BorderThickness = new Thickness(1), //толщина границы
                CornerRadius = new CornerRadius(8), //скругление углов
                Background = System.Windows.Media.Brushes.White
            };


            // создаём вертикальный контейнер для элементов внутри карточки
            var stack = new StackPanel { Margin = new Thickness(10) };

            //элемент image для отображения картинки товара
            var image = new Image { Height = 120, Stretch = System.Windows.Media.Stretch.Uniform };
            
            //сначала путь к папке bin\Debug\, где лежит .exe, Path.Combine склеивает пути: C:\...\bin\Debug\ + Images\laptop.jpg
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, product.ImagePath);
            try
            {
                if (File.Exists(fullPath))
                    //устанавливаем картинку в image
                    image.Source = new BitmapImage(new Uri(fullPath)); 
                else
                {
                    // показываем текст вместо картинки, если файл не найден
                    var errorText = new TextBlock
                    {
                        Text = "Нет картинки",
                        Foreground = Brushes.Red,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        Height = 120
                    };
                    stack.Children.Add(errorText); //добавление заглушки в контейнер
                }

            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка: {ex.Message}");
            }


            //TextBlock для названия товара
            var name = new TextBlock { Text = product.Name, FontWeight = FontWeights.Bold, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 5, 0, 5) };
            
            //TextBlock для цены товара
            var price = new TextBlock { Text = $"{product.Price} руб.", Foreground = System.Windows.Media.Brushes.Green, FontSize = 16, Margin = new Thickness(0, 0, 0, 10) };

            //кнопка "Добавить в корзину"
            var btn = new Button { Content = "Добавить в корзину", Background = System.Windows.Media.Brushes.LightBlue, Padding = new Thickness(5) };
            //подписываемся на событие клика по кнопке
            //при нем вызываем метод добавления в корзину
            btn.Click += (s, e) => AddToCart(product);

            //вертикальный контейнер по порядку
            stack.Children.Add(image);
            stack.Children.Add(name);
            stack.Children.Add(price);
            stack.Children.Add(btn);
            //контейнер внутрь рамки
            border.Child = stack;
            //вернуть готовую карточку
            return border;
        }

        //метод добавления товара в корзину
        private void AddToCart(Products product)
        {
            //поиск в корзине товара с таким же ID
            var existing = Cart.CartItems.FirstOrDefault(i => i.Product.Id == product.Id);
            if (existing != null)
            {
                existing.Quantity++; //добавление количества
            }
            else
            {
                //создаем новый элемент корзины и добавляем в список
                Cart.CartItems.Add(new CartItem { Product = product, Quantity = 1 });
            }

            MainWindow.UpdateCartCount();
            MessageBox.Show($"{product.Name} добавлен в корзину!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
