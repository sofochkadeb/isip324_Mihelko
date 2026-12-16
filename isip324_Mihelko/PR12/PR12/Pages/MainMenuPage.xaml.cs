using System.Windows;
using System.Windows.Controls;

namespace PR12.Pages
{
    public partial class MainMenuPage : Page
    {
        private MainWindow _window;
        public MainMenuPage(MainWindow window) { InitializeComponent(); _window = window; }
        private void BtnStart_Click(object sender, RoutedEventArgs e) { _window.NavigateToGame(); }
    }
}
