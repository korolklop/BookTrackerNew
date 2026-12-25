
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using BookTracker.Models;
using BookTrackerNew.ViewModels;

namespace BookTrackerNew.Views.Pages
{
    public partial class StatisticsView : UserControl, INotifyPropertyChanged
    {
        private readonly MainViewModel _viewModel;

        public ObservableCollection<GenreStatistic> GenreStats { get; } = new();

        private int _totalBooks;
        public int TotalBooks
        {
            get => _totalBooks;
            set { _totalBooks = value; OnPropertyChanged(); }
        }

        private int _readBooks;
        public int ReadBooks
        {
            get => _readBooks;
            set { _readBooks = value; OnPropertyChanged(); }
        }

        private int _readingBooks;
        public int ReadingBooks
        {
            get => _readingBooks;
            set { _readingBooks = value; OnPropertyChanged(); }
        }

        private int _favoriteBooks;
        public int FavoriteBooks
        {
            get => _favoriteBooks;
            set { _favoriteBooks = value; OnPropertyChanged(); }
        }

        private int _totalPages;
        public int TotalPages
        {
            get => _totalPages;
            set { _totalPages = value; OnPropertyChanged(); }
        }

        private double _readPercentage;
        public double ReadPercentage
        {
            get => _readPercentage;
            set { _readPercentage = value; OnPropertyChanged(); }
        }

        private double _averageRating;
        public double AverageRating
        {
            get => _averageRating;
            set { _averageRating = value; OnPropertyChanged(); }
        }

        private string _progressDescription = string.Empty;
        public string ProgressDescription
        {
            get => _progressDescription;
            set { _progressDescription = value; OnPropertyChanged(); }
        }

        private string _ratedBooksDescription = string.Empty;
        public string RatedBooksDescription
        {
            get => _ratedBooksDescription;
            set { _ratedBooksDescription = value; OnPropertyChanged(); }
        }

        public Visibility GenresEmptyVisibility =>
            GenreStats.Count == 0 ? Visibility.Visible : Visibility.Collapsed;

        public event PropertyChangedEventHandler? PropertyChanged;

        public StatisticsView(MainViewModel viewModel)
        {
            InitializeComponent();

            _viewModel = viewModel;
            DataContext = this;

            Refresh();
        }

        public void Refresh()
        {
            var books = _viewModel.Books.ToList();

            TotalBooks = books.Count;

            ReadBooks = books.Count(b => b.Status == "Прочитано");
            ReadingBooks = books.Count(b => b.Status == "Читаю");
            FavoriteBooks = books.Count(b => b.IsFavorite);

            TotalPages = books
                .Where(b => b.Status == "Прочитано" && b.Pages.HasValue)
                .Sum(b => b.Pages!.Value);

            ReadPercentage = TotalBooks == 0
                ? 0
                : (double)ReadBooks / TotalBooks * 100;

            ProgressDescription =
                $"Завершено {ReadBooks} из {TotalBooks} книг";

            var ratedBooks = books
                .Where(b => b.Rating.HasValue)
                .ToList();

            AverageRating = ratedBooks.Count == 0
                ? 0
                : ratedBooks.Average(b => b.Rating!.Value);

            RatedBooksDescription = ratedBooks.Count == 0
                ? "Пока нет оценённых книг"
                : $"Оценено книг: {ratedBooks.Count}";

            GenreStats.Clear();

            var genres = books
                .Where(b => !string.IsNullOrWhiteSpace(b.Genre))
                .GroupBy(b => b.Genre.Trim())
                .Select(g => new GenreStatistic
                {
                    Name = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(g => g.Count);

            foreach (var genre in genres)
                GenreStats.Add(genre);

            OnPropertyChanged(nameof(GenresEmptyVisibility));
        }

        private void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }

    public class GenreStatistic
    {
        public string Name { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
