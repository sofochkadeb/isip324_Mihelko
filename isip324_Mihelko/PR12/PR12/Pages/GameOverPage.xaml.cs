using System.Windows;
using System.Windows.Controls;

namespace PR12.Pages
{
    public partial class GameOverPage : Page
    {
        private MainWindow _window;
        public GameOverPage(MainWindow window, string message)
        {
            InitializeComponent();
            _window = window;
            TxtMessage.Text = message;
        }
        private void BtnRestart_Click(object sender, RoutedEventArgs e) { _window.NavigateToGame(); }
        private void BtnMenu_Click(object sender, RoutedEventArgs e) { _window.NavigateToMenu(); }
    }
}
