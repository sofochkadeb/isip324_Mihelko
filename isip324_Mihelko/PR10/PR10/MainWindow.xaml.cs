using PR10.Auth;
using PR10.Pages;
using System.Windows;
using System.Windows.Controls;

namespace PR10
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new MainPage());
            UpdateAuthUI();
        }

        private void BtnMain_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new MainPage());

        private void BtnProfile_Click(object sender, RoutedEventArgs e)
        {
            if (AuthManager.IsAuthorized)
                MainFrame.Navigate(new ProfilePage());
            else
                MessageBox.Show("Сначала войдите в аккаунт!");
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new Auth.LoginPage(this));

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            AuthManager.Logout();
            UpdateAuthUI();
            MainFrame.Navigate(new MainPage());
        }

        public void UpdateAuthUI()
        {
            if (AuthManager.IsAuthorized)
            {
                BtnLogin.Visibility = Visibility.Collapsed;
                BtnProfile.Visibility = Visibility.Visible;
                BtnLogout.Visibility = Visibility.Visible;
                TxtUserName.Text = $"Привет, {AuthManager.CurrentUser.FullName}!";
            }
            else
            {
                BtnLogin.Visibility = Visibility.Visible;
                BtnProfile.Visibility = Visibility.Collapsed;
                BtnLogout.Visibility = Visibility.Collapsed;
                TxtUserName.Text = "";
            }
        }
    }
}
