using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using PR10.Auth;

namespace PR10.Pages
{
    public partial class TicketPage : Page
    {
        private Sessions _session;
        private Halls _hall;
        private List<SeatViewModel> _seats;
        private decimal _totalPrice;

        public TicketPage(Sessions session, Halls hall, List<SeatViewModel> seats)
        {
            InitializeComponent();
            _session = session;
            _hall = hall;
            _seats = seats;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            TxtMovie.Text = _session.Movies.Title;
            TxtHall.Text = $"Зал №{_hall.Number}";
            TxtDateTime.Text = $"{_session.SessionDate:dd.MM.yyyy HH:mm}";

            var seatInfos = _seats.Select(s => $"{s.RowNumber} ряд, {s.SeatNumber} место").ToList();
            TxtSeats.Text = string.Join("\n", seatInfos);

            _totalPrice = _seats.Count * _session.Price;
            TxtTotal.Text = $"{_totalPrice} ₽";
        }

        private void BtnConfirm_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                foreach (var seat in _seats)
                {
                    var ticket = new Tickets
                    {
                        UserId = AuthManager.CurrentUser.Id,
                        SessionId = _session.Id,
                        SeatRow = seat.RowNumber,
                        SeatNumber = seat.SeatNumber,
                        PurchaseDate = System.DateTime.Now
                    };
                    Core.Context.Tickets.Add(ticket);
                }
                Core.Context.SaveChanges();

                MessageBox.Show($"Билеты успешно оформлены!\nСумма: {_totalPrice} ₽", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService?.Navigate(new MainPage());
            }
            catch (System.Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
