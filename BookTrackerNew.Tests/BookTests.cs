
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using BookTracker.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BookTrackerNew.Tests
{
    [TestClass]
    public class BookTests
    {
        private bool IsValid(Book book)
        {
            var context = new ValidationContext(book);
            var results = new List<ValidationResult>();

            return Validator.TryValidateObject(
                book,
                context,
                results,
                validateAllProperties: true);
        }

        [TestMethod]
        public void ValidBook_ShouldPassValidation()
        {
            var book = new Book
            {
                Title = "Властелин колец",
                Author = "Джон Толкин",
                Genre = "Фэнтези",
                Year = 1954,
                Pages = 1000,
                Rating = 10
            };

            Assert.IsTrue(IsValid(book));
        }

        [TestMethod]
        public void EmptyTitle_ShouldFailValidation()
        {
            var book = new Book
            {
                Title = "",
                Author = "Джон Толкин"
            };

            Assert.IsFalse(IsValid(book));
        }

        [TestMethod]
        public void EmptyAuthor_ShouldFailValidation()
        {
            var book = new Book
            {
                Title = "Властелин колец",
                Author = ""
            };

            Assert.IsFalse(IsValid(book));
        }

        [TestMethod]
        public void TitleLongerThan200Characters_ShouldFailValidation()
        {
            var book = new Book
            {
                Title = new string('A', 201),
                Author = "Автор"
            };

            Assert.IsFalse(IsValid(book));
        }

        [TestMethod]
        public void AuthorLongerThan150Characters_ShouldFailValidation()
        {
            var book = new Book
            {
                Title = "Книга",
                Author = new string('A', 151)
            };

            Assert.IsFalse(IsValid(book));
        }

        [TestMethod]
        public void RatingAbove10_ShouldFailValidation()
        {
            var book = new Book
            {
                Title = "Книга",
                Author = "Автор",
                Rating = 11
            };

            Assert.IsFalse(IsValid(book));
        }

        [TestMethod]
        public void RatingBelow1_ShouldFailValidation()
        {
            var book = new Book
            {
                Title = "Книга",
                Author = "Автор",
                Rating = 0
            };

            Assert.IsFalse(IsValid(book));
        }
    }
}
