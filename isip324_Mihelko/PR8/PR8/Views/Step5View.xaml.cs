using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PR8.Views
{
    /// <summary>
    /// Логика взаимодействия для Step5View.xaml
    /// </summary>
    public partial class Step5View : UserControl
    {
        public Step5View()
        {
            InitializeComponent();
        }

        private void Submit_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Заявка успешно оформлена! Спасибо за обращение.","Успех", 
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
