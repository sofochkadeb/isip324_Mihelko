using PR10.Auth;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace PR10.Pages
{
    public partial class SessionPage : Page
    {
        private Sessions _session;
        private Halls _hall;
        private List<Button> _selectedSeats = new List<Button>();

        public SessionPage(Sessions session)
        {
            InitializeComponent();
            _session = session;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            // Проверка авторизации
            if (!AuthManager.IsAuthorized)
            {
                MessageBox.Show("Для выбора мест необходимо войти в аккаунт!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                NavigationService?.GoBack();
                return;
            }

            _hall = Core.Context.Halls.First(h => h.Id == _session.HallId);

            TxtMovieTitle.Text = _session.Movies.Title;
            TxtSessionInfo.Text = $"{_session.SessionDate:dd.MM.yyyy HH:mm}";
            TxtHallInfo.Text = $"Зал №{_hall.Number} | Рейтинг зала: {_hall.Rating:F1} ⭐";

            BuildSeats();
        }

        private void BuildSeats()
        {
            SeatsGrid.Items.Clear();
            _selectedSeats.Clear();

            // Получаем уже занятые места
            var bookedSeats = Core.Context.Tickets
                .Where(t => t.SessionId == _session.Id)
                .Select(t => new { t.SeatRow, t.SeatNumber })
                .ToList();

            for (int row = 1; row <= _hall.RowsCount; row++)
            {
                var rowPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 3, 0, 3) };

                // Номер ряда
                rowPanel.Children.Add(new TextBlock { Text = $"{row} ряд: ", Width = 60, VerticalAlignment = VerticalAlignment.Center, FontSize = 12 });

                for (int seat = 1; seat <= _hall.SeatsPerRow; seat++)
                {
                    var btn = new Button
                    {
                        Content = seat.ToString(),
                        Width = 35,
                        Height = 30,
                        Margin = new Thickness(2),
                        FontSize = 12,
                        Tag = new { Row = row, Seat = seat }
                    };

                    bool isBooked = bookedSeats.Any(s => s.SeatRow == row && s.SeatNumber == seat);

                    if (isBooked)
                    {
                        btn.Background = Brushes.Red;
                        btn.IsEnabled = false;
                    }
                    else
                    {
                        btn.Background = Brushes.LightGreen;
                        btn.Click += Seat_Click;
                    }

                    rowPanel.Children.Add(btn);
                }

                SeatsGrid.Items.Add(rowPanel);
            }

            UpdateSelectedText();
        }

        private void Seat_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            if (btn.Background == Brushes.LightGreen)
            {
                btn.Background = Brushes.Blue;
                _selectedSeats.Add(btn);
            }
            else if (btn.Background == Brushes.Blue)
            {
                btn.Background = Brushes.LightGreen;
                _selectedSeats.Remove(btn);
            }
            UpdateSelectedText();
        }

        private void UpdateSelectedText()
        {
            if (_selectedSeats.Count == 0)
            {
                TxtSelected.Text = "Места не выбраны";
            }
            else
            {
                var seats = _selectedSeats.Select(b =>
                {
                    dynamic tag = b.Tag;
                    return $"{tag.Row} ряд, {tag.Seat} место";
                });
                decimal total = _selectedSeats.Count * _session.Price;
                TxtSelected.Text = $"Выбрано: {_selectedSeats.Count} | {string.Join("; ", seats)} | Итого: {total} ₽";
            }
        }

        private void BtnBuy_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedSeats.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одно место!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NavigationService?.Navigate(new TicketPage(_session, _hall, new List<Button>(_selectedSeats)));
        }
    }
}
