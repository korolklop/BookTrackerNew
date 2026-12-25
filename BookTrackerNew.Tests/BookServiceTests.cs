using BookTracker.Data;
using BookTracker.Models;
using BookTrackerNew.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BookTrackerNew.Tests
{
    [TestClass]
    public class BookServiceTests
    {
        private SqliteConnection _connection = null!;
        private AppDbContext _context = null!;
        private BookService _service = null!;

        [TestInitialize]
        public async Task Setup()
        {
            _connection = new SqliteConnection("Data Source=:memory:");
            await _connection.OpenAsync();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new AppDbContext(options);

            await _context.Database.EnsureCreatedAsync();

            _service = new BookService(_context);
        }

        [TestCleanup]
        public async Task Cleanup()
        {
            await _context.DisposeAsync();
            await _connection.DisposeAsync();
        }

        [TestMethod]
        public async Task AddAsync_ShouldAddBook()
        {
            var book = new Book
            {
                Title = "Властелин колец",
                Author = "Джон Толкин"
            };

            await _service.AddAsync(book);

            var result = await _context.Books
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == book.Id);

            Assert.IsNotNull(result);
            Assert.AreEqual("Властелин колец", result.Title);
        }

        [TestMethod]
        public async Task GetAllAsync_ShouldReturnAllBooks()
        {
            await _service.AddAsync(new Book
            {
                Title = "Книга 1",
                Author = "Автор 1"
            });

            await _service.AddAsync(new Book
            {
                Title = "Книга 2",
                Author = "Автор 2"
            });

            var result = await _service.GetAllAsync();

            Assert.AreEqual(2, result.Count);
        }

        [TestMethod]
        public async Task GetByIdAsync_ShouldReturnCorrectBook()
        {
            var book = new Book
            {
                Title = "Дюна",
                Author = "Фрэнк Герберт"
            };

            await _service.AddAsync(book);

            var result = await _service.GetByIdAsync(book.Id);

            Assert.IsNotNull(result);
            Assert.AreEqual(book.Id, result.Id);
            Assert.AreEqual("Дюна", result.Title);
        }

        [TestMethod]
        public async Task UpdateAsync_ShouldUpdateBook()
        {
            var book = new Book
            {
                Title = "Старое название",
                Author = "Автор"
            };

            await _service.AddAsync(book);

            book.Title = "Новое название";

            await _service.UpdateAsync(book);

            var result = await _context.Books
                .AsNoTracking()
                .FirstOrDefaultAsync(b => b.Id == book.Id);

            Assert.IsNotNull(result);
            Assert.AreEqual("Новое название", result.Title);
        }

        [TestMethod]
        public async Task DeleteAsync_ShouldDeleteBook()
        {
            var book = new Book
            {
                Title = "Книга для удаления",
                Author = "Автор"
            };

            await _service.AddAsync(book);

            await _service.DeleteAsync(book.Id);

            var result = await _service.GetByIdAsync(book.Id);

            Assert.IsNull(result);
        }
    }
}