using System.Windows;
using System.Windows.Controls;
using PR11.Pages;

namespace PR11
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new BuilderPage());
        }

        private void BtnBuilder_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new BuilderPage());
        private void BtnAssemblies_Click(object sender, RoutedEventArgs e) => MainFrame.Navigate(new AssembliesPage());
    }
}
