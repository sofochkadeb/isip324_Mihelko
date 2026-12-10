using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using PR10.Auth;

namespace PR10.Pages
{
    public partial class SessionPage : Page
    {
        private Sessions _session;
        private Halls _hall;
        private List<SeatViewModel> _allSeats = new List<SeatViewModel>();

        public SessionPage(Sessions session)
        {
            InitializeComponent();
            _session = session;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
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
            _allSeats.Clear();

            // Получаем занятые места из БД
            var bookedSeats = Core.Context.Tickets
                .Where(t => t.SessionId == _session.Id)
                .Select(t => new { t.SeatRow, t.SeatNumber })
                .ToList();

            var rows = new List<RowViewModel>();
            for (int row = 1; row <= _hall.RowsCount; row++)
            {
                var rowVm = new RowViewModel { RowNumber = row };

                for (int seat = 1; seat <= _hall.SeatsPerRow; seat++)
                {
                    bool isBooked = bookedSeats.Any(s => s.SeatRow == row && s.SeatNumber == seat);

                    var seatVm = new SeatViewModel
                    {
                        RowNumber = row,
                        SeatNumber = seat,
                        IsBooked = isBooked,
                        IsSelected = false
                    };

                    _allSeats.Add(seatVm);
                    rowVm.Seats.Add(seatVm);
                }

                rows.Add(rowVm);
            }

            RowsList.ItemsSource = rows;
            UpdateSelectedText();
        }

        private void Seat_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var seat = btn?.Tag as SeatViewModel;
            if (seat == null || seat.IsBooked) return;

            seat.IsSelected = !seat.IsSelected;
            UpdateSelectedText();
        }

        private void UpdateSelectedText()
        {
            var selected = _allSeats.Where(s => s.IsSelected).ToList();

            if (selected.Count == 0)
            {
                TxtSelected.Text = "Места не выбраны";
            }
            else
            {
                var seats = selected.Select(s => $"{s.RowNumber} ряд, {s.SeatNumber} место");
                decimal total = selected.Count * _session.Price;
                TxtSelected.Text = $"Выбрано: {selected.Count} | {string.Join("; ", seats)} | Итого: {total} ₽";
            }
        }

        private void BtnBuy_Click(object sender, RoutedEventArgs e)
        {
            var selected = _allSeats.Where(s => s.IsSelected).ToList();

            if (selected.Count == 0)
            {
                MessageBox.Show("Выберите хотя бы одно место!", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            NavigationService?.Navigate(new TicketPage(_session, _hall, selected));
        }
    }

    public class RowViewModel
    {
        public int RowNumber { get; set; }
        public List<SeatViewModel> Seats { get; set; } = new List<SeatViewModel>();
    }

    public class SeatViewModel : INotifyPropertyChanged
    {
        public int RowNumber { get; set; }
        public int SeatNumber { get; set; }

        private bool _isBooked;
        public bool IsBooked
        {
            get => _isBooked;
            set { _isBooked = value; OnPropertyChanged(); }
        }

        private bool _isSelected;
        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}