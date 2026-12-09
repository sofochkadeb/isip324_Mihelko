using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PR10.Auth
{
    public partial class RegisterPage : Page
    {
        private MainWindow _mainWindow;

        // Конструктор принимает MainWindow, чтобы потом обновить кнопки входа/выхода
        public RegisterPage(MainWindow mainWindow)
        {
            InitializeComponent();
            _mainWindow = mainWindow;
        }

        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            // Получаем данные из полей
            string login = TxtLogin.Text.Trim();
            string password = TxtPassword.Password;
            string email = TxtEmail.Text.Trim();
            string fullName = TxtFullName.Text.Trim();

            // 1. Проверка на пустые поля
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) ||
                string.IsNullOrEmpty(email) || string.IsNullOrEmpty(fullName))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 2. Проверка: существует ли уже такой логин в БД
            if (Core.Context.Users.Any(u => u.Login == login))
            {
                MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 3. Создаём нового пользователя
            var newUser = new Users
            {
                Login = login,
                Password = password, // В реальном проекте пароль нужно хешировать, но для учебной работы сойдёт
                Email = email,
                FullName = fullName
            };

            // 4. Сохраняем в БД
            Core.Context.Users.Add(newUser);
            Core.Context.SaveChanges();

            // 5. Успех и переход на страницу входа
            MessageBox.Show("Регистрация успешна! Теперь войдите в аккаунт.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            NavigationService?.Navigate(new LoginPage(_mainWindow));
        }

        private void BtnBackToLogin_Click(object sender, RoutedEventArgs e)
        {
            // Возврат на страницу входа без регистрации
            NavigationService?.Navigate(new LoginPage(_mainWindow));
        }
    }
}