
using System;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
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
            WindowHeading.Text = "Редактирование книги";

            TitleBox.Text = book.Title;
            AuthorBox.Text = book.Author;
            GenreBox.Text = book.Genre;
            YearBox.Text = book.Year?.ToString() ?? "";
            PagesBox.Text = book.Pages?.ToString() ?? "";
            NotesBox.Text = book.Notes ?? "";
            CoverPathBox.Text = book.CoverPath ?? "";

            foreach (ComboBoxItem item in StatusBox.Items)
            {
                if (item.Content?.ToString() == book.Status)
                {
                    StatusBox.SelectedItem = item;
                    break;
                }
            }

            if (book.Rating.HasValue)
            {
                foreach (ComboBoxItem item in RatingBox.Items)
                {
                    if (item.Tag?.ToString() == book.Rating.Value.ToString())
                    {
                        RatingBox.SelectedItem = item;
                        break;
                    }
                }
            }
        }

        private void ChooseCoverButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog
            {
                Title = "Выберите обложку книги",
                Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.webp"
            };

            if (dialog.ShowDialog() == true)
            {
                CoverPathBox.Text = dialog.FileName;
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

            int? year = null;
            if (!string.IsNullOrWhiteSpace(YearBox.Text))
            {
                if (!int.TryParse(YearBox.Text, out int parsedYear) ||
                    parsedYear <= 0)
                {
                    MessageBox.Show("Год должен быть положительным числом.");
                    return;
                }

                year = parsedYear;
            }

            int? pages = null;
            if (!string.IsNullOrWhiteSpace(PagesBox.Text))
            {
                if (!int.TryParse(PagesBox.Text, out int parsedPages) ||
                    parsedPages <= 0)
                {
                    MessageBox.Show("Количество страниц должно быть положительным числом.");
                    return;
                }

                pages = parsedPages;
            }

            NewBook = _existingBook ?? new Book();

            NewBook.Title = TitleBox.Text.Trim();
            NewBook.Author = AuthorBox.Text.Trim();
            NewBook.Genre = GenreBox.Text.Trim();
            NewBook.Year = year;
            NewBook.Pages = pages;

            NewBook.Status =
                (StatusBox.SelectedItem as ComboBoxItem)?.Content?.ToString()
                ?? "Хочу прочитать";

            string? ratingTag =
                (RatingBox.SelectedItem as ComboBoxItem)?.Tag?.ToString();

            NewBook.Rating = int.TryParse(ratingTag, out int rating)
                ? rating
                : null;

            NewBook.Notes = NotesBox.Text.Trim();
            NewBook.CoverPath = CoverPathBox.Text.Trim();

            DialogResult = true;
        }
    }
}
