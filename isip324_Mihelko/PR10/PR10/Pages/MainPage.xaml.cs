using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;

namespace PR10.Pages
{
    public partial class MainPage : Page
    {
        private List<Movies> _allMovies = new List<Movies>();
        private List<Movies> _filteredMovies;

        public MainPage()
        {
            InitializeComponent();
            CmbSort.SelectedIndex = 0;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            _allMovies = Core.Context.Movies.ToList();
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_allMovies == null) return;

            var query = _allMovies.AsEnumerable();

            // Поиск по названию
            string searchText = TxtSearch.Text?.Trim().ToLower() ?? "";
            if (!string.IsNullOrEmpty(searchText))
            {
                query = query.Where(m => m.Title.ToLower().Contains(searchText));
            }

            // Сортировка
            switch (CmbSort.SelectedIndex)
            {
                case 0: query = query.OrderBy(m => m.Title); break;
                case 1: query = query.OrderByDescending(m => m.Rating); break;
                case 2: query = query.OrderByDescending(m => m.ReleaseDate); break;
            }

            _filteredMovies = query.ToList();
            MoviesList.ItemsSource = _filteredMovies;
            TxtCount.Text = $"Найдено фильмов: {_filteredMovies.Count}";
        }

        private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void CmbSort_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();

        private void Movie_Click(object sender, MouseButtonEventArgs e)
        {
            var movie = (sender as Border)?.Tag as Movies;
            if (movie != null)
                NavigationService?.Navigate(new MoviePage(movie));
        }

        private void Image_Loaded(object sender, RoutedEventArgs e)
        {
            var image = sender as Image;
            string path = image?.Tag as string;
            if (string.IsNullOrEmpty(path)) return;

            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);
            if (File.Exists(fullPath))
                image.Source = new BitmapImage(new Uri(fullPath));
        }
    }
}
