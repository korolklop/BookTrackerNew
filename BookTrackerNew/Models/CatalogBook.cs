
namespace BookTracker.Models
{
    public class CatalogBook
    {
        public string GoogleBooksId { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public string Genre { get; set; } = string.Empty;

        public int? Year { get; set; }

        public string Description { get; set; } = string.Empty;

        public string Thumbnail { get; set; } = string.Empty;

        public bool IsFavorite { get; set; }
    }
}
