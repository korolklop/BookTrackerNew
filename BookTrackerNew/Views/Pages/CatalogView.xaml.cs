
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using BookTracker.Models;
using BookTrackerNew.Services;
using BookTrackerNew.ViewModels;

namespace BookTrackerNew.Views.Pages
{
    public partial class CatalogView : UserControl
    {
        private readonly CatalogService _catalogService;
        private readonly MainViewModel _viewModel;

        private CancellationTokenSource? _searchCancellation;

        private readonly ObservableCollection<CatalogBook> _books = new();
        private readonly ObservableCollection<CatalogBook> _recommendations = new();
        private readonly ObservableCollection<CatalogBook> _popularBooks = new();

        private bool _isLoaded;
        private bool _isLoading;

        public CatalogView(
            CatalogService catalogService,
            MainViewModel viewModel)
        {
            InitializeComponent();

            _catalogService = catalogService;
            _viewModel = viewModel;

            BooksPanel.ItemsSource = _books;
            RecommendationsPanel.ItemsSource = _recommendations;
            PopularPanel.ItemsSource = _popularBooks;

            SearchBox.TextChanged += SearchBox_TextChanged;
            Loaded += CatalogView_Loaded;
        }

        private async void CatalogView_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            if (_isLoaded || _isLoading)
                return;

            await LoadHomeAsync();
        }

        private async Task LoadHomeAsync()
        {
            _isLoading = true;
            LoadingText.Visibility = Visibility.Visible;
            HomePanel.Visibility = Visibility.Visible;
            SearchResultsPanel.Visibility = Visibility.Collapsed;

            try
            {
                var genres = _viewModel.Books
                    .Select(b => b.Genre)
                    .Where(g => !string.IsNullOrWhiteSpace(g))
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .Take(3)
                    .ToList();

                var popularTask = _catalogService.GetPopularAsync();

                var recommendationsTask = genres.Count > 0
                    ? _catalogService.GetRecommendationsAsync(genres)
                    : Task.FromResult(new List<CatalogBook>());

                await Task.WhenAll(popularTask, recommendationsTask);

                var popular = await popularTask;
                var recommendations = await recommendationsTask;

                // Если жанров в библиотеке нет,
                // используем общую подборку.
                if (recommendations.Count == 0)
                {
                    recommendations = popular
                        .Take(12)
                        .ToList();
                }

                _popularBooks.Clear();
                _recommendations.Clear();

                foreach (var book in popular)
                {
                    if (FindBook(book) != null)
                        continue;

                    UpdateBookState(book);
                    _popularBooks.Add(book);
                }

                foreach (var book in recommendations)
                {
                    if (FindBook(book) != null)
                        continue;

                    UpdateBookState(book);
                    _recommendations.Add(book);
                }

                _isLoaded = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить подборки книг.\n" + ex.Message,
                    "BookTracker",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
            finally
            {
                _isLoading = false;
                LoadingText.Visibility = Visibility.Collapsed;
            }
        }

        private async void SearchBox_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            _searchCancellation?.Cancel();
            _searchCancellation?.Dispose();

            _searchCancellation = new CancellationTokenSource();
            var token = _searchCancellation.Token;

            string query = SearchBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(query))
            {
                _books.Clear();

                HomePanel.Visibility = Visibility.Visible;
                SearchResultsPanel.Visibility = Visibility.Collapsed;

                if (!_isLoaded && !_isLoading)
                    await LoadHomeAsync();

                return;
            }

            HomePanel.Visibility = Visibility.Collapsed;
            SearchResultsPanel.Visibility = Visibility.Visible;

            try
            {
                await Task.Delay(600, token);

                var results = await _catalogService.SearchAsync(query, token);

                if (token.IsCancellationRequested)
                    return;

                _books.Clear();

                foreach (var book in results)
                {
                    UpdateBookState(book);
                    _books.Add(book);
                }

                SearchEmptyText.Visibility = results.Count == 0
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить каталог.\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private Book? FindBook(CatalogBook catalogBook)
        {
            return _viewModel.Books.FirstOrDefault(book =>
                string.Equals(
                    book.Title.Trim(),
                    catalogBook.Title.Trim(),
                    StringComparison.OrdinalIgnoreCase) &&
                string.Equals(
                    book.Author.Trim(),
                    catalogBook.Author.Trim(),
                    StringComparison.OrdinalIgnoreCase));
        }

        private void UpdateBookState(CatalogBook catalogBook)
        {
            var savedBook = FindBook(catalogBook);
            catalogBook.IsFavorite = savedBook?.IsFavorite == true;
        }

        private void RefreshCatalogBookStates(CatalogBook changedBook)
        {
            var allBooks = _books
                .Concat(_recommendations)
                .Concat(_popularBooks);

            foreach (var book in allBooks)
            {
                if (string.Equals(
                        book.Title.Trim(),
                        changedBook.Title.Trim(),
                        StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(
                        book.Author.Trim(),
                        changedBook.Author.Trim(),
                        StringComparison.OrdinalIgnoreCase))
                {
                    book.IsFavorite = changedBook.IsFavorite;
                }
            }
        }

        private async void AddToLibraryButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not Button button ||
                button.DataContext is not CatalogBook catalogBook)
                return;

            if (FindBook(catalogBook) != null)
            {
                button.Content = "Уже в библиотеке ✓";
                button.IsEnabled = false;
                return;
            }

            var book = new Book
            {
                Title = catalogBook.Title,
                Author = catalogBook.Author,
                Genre = catalogBook.Genre,
                Year = catalogBook.Year,
                CoverPath = catalogBook.Thumbnail,
                Status = "Хочу прочитать",
                DateAdded = DateTime.Now
            };

            try
            {
                await _viewModel.AddBookAsync(book);

                button.Content = "Добавлено ✓";
                button.IsEnabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось добавить книгу.\n" + ex.Message,
                    "BookTracker",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }

        private async void FavoriteButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not Button button ||
                button.DataContext is not CatalogBook catalogBook)
                return;

            try
            {
                var savedBook = FindBook(catalogBook);

                if (savedBook == null)
                {
                    savedBook = new Book
                    {
                        Title = catalogBook.Title,
                        Author = catalogBook.Author,
                        Genre = catalogBook.Genre,
                        Year = catalogBook.Year,
                        CoverPath = catalogBook.Thumbnail,
                        Status = "Хочу прочитать",
                        DateAdded = DateTime.Now,
                        IsFavorite = true
                    };

                    await _viewModel.AddBookAsync(savedBook);
                }
                else
                {
                    savedBook.IsFavorite = !savedBook.IsFavorite;
                    await _viewModel.UpdateBookAsync(savedBook);
                }

                catalogBook.IsFavorite = savedBook.IsFavorite;

                RefreshCatalogBookStates(catalogBook);

                button.Content = catalogBook.IsFavorite ? "♥" : "♡";
                button.Foreground = new SolidColorBrush(
                    (Color)ColorConverter.ConvertFromString(
                        catalogBook.IsFavorite ? "#F05268" : "#AAA3C7"));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось изменить избранное.\n" + ex.Message,
                    "BookTracker",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
    }
}
