
using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using BookTracker.Models;
using BookTrackerNew.Services;

namespace BookTrackerNew.Views
{
    public partial class CatalogWindow : Window
    {
        private readonly CatalogService _catalogService;
        private CancellationTokenSource? _searchCancellation;

        private readonly ObservableCollection<CatalogBook> _books = new();

        public CatalogWindow(CatalogService catalogService)
        {
            InitializeComponent();

            _catalogService = catalogService;

            BooksPanel.ItemsSource = _books;

            SearchBox.TextChanged += SearchBox_TextChanged;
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
                return;
            }

            try
            {
                // Ждём, пока пользователь закончит вводить текст
                await Task.Delay(600, token);

                var results = await _catalogService.SearchAsync(query, token);

                if (token.IsCancellationRequested)
                    return;

                _books.Clear();

                foreach (var book in results)
                    _books.Add(book);
            }
            catch (OperationCanceledException)
            {
                // Пользователь продолжил вводить текст.
                // Старый поиск больше не нужен.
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

        private async Task SearchBooksAsync(string query)
        {
            try
            {
                var results = await _catalogService.SearchAsync(query);

                if (SearchBox.Text.Trim() != query)
                    return;

                _books.Clear();

                foreach (var book in results)
                    _books.Add(book);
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
    }
}
