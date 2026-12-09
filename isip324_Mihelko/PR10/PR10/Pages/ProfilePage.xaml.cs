using PR10.Auth;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace PR10.Pages
{
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (!AuthManager.IsAuthorized)
            {
                NavigationService?.Navigate(new Auth.LoginPage(Application.Current.MainWindow as MainWindow));
                return;
            }

            var user = AuthManager.CurrentUser;
            TxtFullName.Text = $"ФИО: {user.FullName}";
            TxtLogin.Text = $"Логин: {user.Login}";
            TxtEmail.Text = $"Email: {user.Email}";

            var tickets = Core.Context.Tickets
                .Where(t => t.UserId == user.Id)
                .OrderByDescending(t => t.PurchaseDate)
                .ToList();

            if (tickets.Count == 0)
            {
                TxtNoTickets.Visibility = Visibility.Visible;
            }
            else
            {
                TicketsList.ItemsSource = tickets;
            }
        }
    }
}