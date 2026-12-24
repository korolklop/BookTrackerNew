
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using BookTrackerNew.Services;
using BookTracker.Models;

namespace BookTrackerNew.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private readonly IBookService _bookService;

        public ObservableCollection<Book> Books { get; }
            = new();

        public ObservableCollection<Book> FilteredBooks { get; }
            = new();

        private string _searchText = string.Empty;

        public string SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged();
                    ApplyFilter();
                }
            }
        }

        public int TotalBooks => Books.Count;

        public int ReadBooks =>
            Books.Count(b => b.Status == "Прочитано");

        public MainViewModel(IBookService bookService)
        {
            _bookService = bookService;
        }

        public async Task LoadBooksAsync()
        {
            var books = await _bookService.GetAllAsync();

            Books.Clear();

            foreach (var book in books)
            {
                Books.Add(book);
            }

            ApplyFilter();

            OnPropertyChanged(nameof(TotalBooks));
            OnPropertyChanged(nameof(ReadBooks));
        }
        public async Task AddBookAsync(Book book)
        {
            await _bookService.AddAsync(book);

            Books.Add(book);

            ApplyFilter();

            OnPropertyChanged(nameof(TotalBooks));
            OnPropertyChanged(nameof(ReadBooks));
        }

        private void ApplyFilter()
        {
            FilteredBooks.Clear();

            var filtered = Books.Where(book =>
                string.IsNullOrWhiteSpace(SearchText) ||
                book.Title.Contains(SearchText,
                    System.StringComparison.OrdinalIgnoreCase) ||
                book.Author.Contains(SearchText,
                    System.StringComparison.OrdinalIgnoreCase));

            foreach (var book in filtered)
            {
                FilteredBooks.Add(book);
            }
        }
        public async Task DeleteBookAsync(Book book)
        {
            await _bookService.DeleteAsync(book.Id);

            Books.Remove(book);
            FilteredBooks.Remove(book);

            OnPropertyChanged(nameof(TotalBooks));
            OnPropertyChanged(nameof(ReadBooks));
        }
        public async Task UpdateBookAsync(Book book)
        {
            await _bookService.UpdateAsync(book);

            ApplyFilter();

            OnPropertyChanged(nameof(TotalBooks));
            OnPropertyChanged(nameof(ReadBooks));
        }
       
    }
}
