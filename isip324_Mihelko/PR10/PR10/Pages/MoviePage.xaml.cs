using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace PR10.Pages
{
    public partial class MoviePage : Page
    {
        private Movies _movie;

        public MoviePage(Movies movie)
        {
            InitializeComponent();
            _movie = movie;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            TxtTitle.Text = _movie.Title;
            TxtRating.Text = _movie.Rating.ToString("F1");
            TxtAge.Text = _movie.AgeRating + "+";
            TxtDescription.Text = _movie.Description ?? "Описание отсутствует";

            // Жанры (через навигационное свойство — EF сам сделает JOIN)
            var genres = _movie.Genres.Select(g => g.Name).ToList();
            TxtGenres.Text = string.Join(", ", genres);
            TxtGenres.Text = string.Join(", ", genres);

            // Постер
            if (!string.IsNullOrEmpty(_movie.PosterPath))
            {
                string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _movie.PosterPath);
                if (File.Exists(fullPath))
                    ImgPoster.Source = new BitmapImage(new Uri(fullPath));
            }

            // Сеансы
            var sessions = Core.Context.Sessions
                .Where(s => s.MovieId == _movie.Id)
                .OrderBy(s => s.SessionDate)
                .ToList();
            SessionsList.ItemsSource = sessions;
        }

        private void Session_Click(object sender, MouseButtonEventArgs e)
        {
            var session = (sender as Border)?.Tag as Sessions;
            if (session != null)
                NavigationService?.Navigate(new SessionPage(session));
        }
    }
}
