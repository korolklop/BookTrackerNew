
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using BookTrackerNew.ViewModels;
using BookTracker.Models;

namespace BookTrackerNew.Views.Pages
{
    public partial class FavoritesView : UserControl
    {
        private readonly MainViewModel _viewModel;

        public FavoritesView(MainViewModel viewModel)
        {
            InitializeComponent();

            _viewModel = viewModel;

            FavoritesPanel.ItemsSource = _viewModel.Books
                .Where(book => book.IsFavorite)
                .ToList();

            RefreshFavorites();
        }

        public void RefreshFavorites()
        {
            var favorites = _viewModel.Books
                .Where(book => book.IsFavorite)
                .ToList();

            FavoritesPanel.ItemsSource = favorites;

            EmptyPanel.Visibility = favorites.Count == 0
                ? Visibility.Visible
                : Visibility.Collapsed;

            CountText.Text = favorites.Count switch
            {
                1 => "1 книга",
                2 or 3 or 4 => $"{favorites.Count} книги",
                _ => $"{favorites.Count} книг"
            };
        }

        private async void RemoveFavorite_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is Button button &&
                button.DataContext is Book book)
            {
                book.IsFavorite = false;

                await _viewModel.UpdateBookAsync(book);

                RefreshFavorites();
            }
        }
    }
}
