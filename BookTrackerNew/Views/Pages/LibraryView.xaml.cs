
using System.Windows;
using System.Windows.Controls;
using BookTracker.Models;
using BookTrackerNew.ViewModels;

namespace BookTrackerNew.Views.Pages
{
    public partial class LibraryView : UserControl
    {
        private readonly MainViewModel _viewModel;

        public LibraryView(MainViewModel viewModel)
        {
            InitializeComponent();

            _viewModel = viewModel;
            DataContext = _viewModel;

            _viewModel.FilteredBooks.CollectionChanged +=
                (_, _) => UpdateEmptyState();

            UpdateEmptyState();
        }

        private void UpdateEmptyState()
        {
            EmptyPanel.Visibility =
                _viewModel.FilteredBooks.Count == 0
                    ? Visibility.Visible
                    : Visibility.Collapsed;
        }

        private async void AddBookButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            var window = new AddBookWindow
            {
                Owner = Window.GetWindow(this)
            };

            if (window.ShowDialog() == true &&
                window.NewBook != null)
            {
                await _viewModel.AddBookAsync(window.NewBook);
            }
        }

        private async void EditBookButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is Button button &&
                button.DataContext is Book book)
            {
                var window = new AddBookWindow(book)
                {
                    Owner = Window.GetWindow(this)
                };

                if (window.ShowDialog() == true &&
                    window.NewBook != null)
                {
                    await _viewModel.UpdateBookAsync(window.NewBook);
                }
            }
        }

        private async void DeleteBookButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is Button button &&
                button.DataContext is Book book)
            {
                var result = MessageBox.Show(
                    $"Удалить книгу «{book.Title}»?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    await _viewModel.DeleteBookAsync(book);
                }
            }
        }
    }
}
