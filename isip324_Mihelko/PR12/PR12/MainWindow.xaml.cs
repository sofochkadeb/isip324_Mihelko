using System.Windows;
using PR12.Pages;

namespace PR12
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new MainMenuPage(this));
        }

        public void NavigateToGame() { MainFrame.Navigate(new GamePage(this)); }
        public void NavigateToMenu() { MainFrame.Navigate(new MainMenuPage(this)); }
        public void NavigateToGameOver(string message) { MainFrame.Navigate(new GameOverPage(this, message)); }
    }
}
