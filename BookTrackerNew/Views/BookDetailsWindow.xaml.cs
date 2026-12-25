
using System.Windows;
using BookTracker.Models;
using BookTrackerNew.ViewModels;

namespace BookTrackerNew.Views
{
    public partial class BookDetailsWindow : Window
    {
        private readonly Book _book;
        private readonly MainViewModel _viewModel;

        public BookDetailsWindow(Book book, MainViewModel viewModel)
        {
            InitializeComponent();

            _book = book;
            _viewModel = viewModel;

            DataContext = _book;
        }

        private async void EditButton_Click(object sender, RoutedEventArgs e)
        {
            var window = new AddBookWindow(_book)
            {
                Owner = this
            };

            if (window.ShowDialog() == true && window.NewBook != null)
            {
                await _viewModel.UpdateBookAsync(window.NewBook);
                DataContext = null;
                DataContext = _book;
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
