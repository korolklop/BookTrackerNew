
using System;
using System.Windows;
using System.Windows.Controls;
using BookTracker.Models;

namespace BookTrackerNew.Views
{
    public partial class AddBookWindow : Window
    {
        public Book? NewBook { get; private set; }

        private readonly Book? _existingBook;

        public AddBookWindow()
        {
            InitializeComponent();
            Title = "Добавить книгу";
        }

        public AddBookWindow(Book book) : this()
        {
            _existingBook = book;

            Title = "Редактировать книгу";
            TitleBox.Text = book.Title;
            AuthorBox.Text = book.Author;
            GenreBox.Text = book.Genre;
            YearBox.Text = book.Year?.ToString() ?? "";
            PagesBox.Text = book.Pages?.ToString() ?? "";

            foreach (ComboBoxItem item in StatusBox.Items)
            {
                if (item.Content?.ToString() == book.Status)
                {
                    StatusBox.SelectedItem = item;
                    break;
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleBox.Text) ||
                string.IsNullOrWhiteSpace(AuthorBox.Text))
            {
                MessageBox.Show("Заполни название и автора книги.");
                return;
            }

            if (!int.TryParse(YearBox.Text, out int year) &&
                !string.IsNullOrWhiteSpace(YearBox.Text))
            {
                MessageBox.Show("Год должен быть числом.");
                return;
            }

            if (!int.TryParse(PagesBox.Text, out int pages) &&
                !string.IsNullOrWhiteSpace(PagesBox.Text))
            {
                MessageBox.Show("Количество страниц должно быть числом.");
                return;
            }

            NewBook = _existingBook ?? new Book();

            NewBook.Title = TitleBox.Text.Trim();
            NewBook.Author = AuthorBox.Text.Trim();
            NewBook.Genre = GenreBox.Text.Trim();
            NewBook.Year = string.IsNullOrWhiteSpace(YearBox.Text) ? null : year;
            NewBook.Pages = string.IsNullOrWhiteSpace(PagesBox.Text) ? null : pages;
            NewBook.Status = (StatusBox.SelectedItem as ComboBoxItem)?.Content?.ToString()
                             ?? "Хочу прочитать";

            DialogResult = true;
        }
    }
}
