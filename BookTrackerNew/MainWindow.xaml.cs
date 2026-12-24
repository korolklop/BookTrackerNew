
using System.Windows;
using System.Windows.Controls;
using BookTrackerNew.Services;
using BookTrackerNew.ViewModels;
using BookTrackerNew.Views.Pages;

namespace BookTrackerNew
{
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _viewModel;
        private readonly CatalogService _catalogService;

        private readonly LibraryView _libraryView;
        private readonly CatalogView _catalogView;
        private readonly FavoritesView _favoritesView;
        private readonly StatisticsView _statisticsView;
        private readonly SettingsView _settingsView;

        public MainWindow(
            MainViewModel viewModel,
            CatalogService catalogService)
        {
            InitializeComponent();

            _viewModel = viewModel;
            _catalogService = catalogService;

            _libraryView = new LibraryView(_viewModel);
            _catalogView = new CatalogView(_catalogService, _viewModel);
            _favoritesView = new FavoritesView(_viewModel);
            _statisticsView = new StatisticsView();
            _settingsView = new SettingsView();

            MainContent.Content = _libraryView;

            Loaded += async (_, _) =>
            {
                await _viewModel.LoadBooksAsync();
            };
        }

        private void Library_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = _libraryView;
        }

        private void Catalog_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = _catalogView;
        }

        private void Favorites_Click(object sender, RoutedEventArgs e)
        {
            _favoritesView.RefreshFavorites();
            MainContent.Content = _favoritesView;
        }

        private void Statistics_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = _statisticsView;
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            MainContent.Content = _settingsView;
        }
    }
}
