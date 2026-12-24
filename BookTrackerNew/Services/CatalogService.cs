
using BookTracker.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace BookTrackerNew.Services
{
    public class CatalogService
    {
        private readonly HttpClient _httpClient;

        public CatalogService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<CatalogBook>> SearchAsync(
            string query,
            CancellationToken cancellationToken = default)
        {
            var books = new List<CatalogBook>();

            if (string.IsNullOrWhiteSpace(query))
                return books;

            string url =
                "https://openlibrary.org/search.json?q=" +
                Uri.EscapeDataString(query) +
                "&fields=key,title,author_name,first_publish_year,cover_i,subject" +
                "&limit=20";

            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.UserAgent.ParseAdd("BookTracker/1.0");

            using var response = await _httpClient.SendAsync(
                request, cancellationToken);

            response.EnsureSuccessStatusCode();

            using var stream = await response.Content.ReadAsStreamAsync(
                cancellationToken);

            using var document = await JsonDocument.ParseAsync(
                stream, cancellationToken: cancellationToken);

            if (!document.RootElement.TryGetProperty("docs", out var docs))
                return books;

            foreach (var item in docs.EnumerateArray())
            {
                string GetText(string property)
                {
                    if (item.TryGetProperty(property, out var value) &&
                        value.ValueKind == JsonValueKind.String)
                        return value.GetString() ?? string.Empty;

                    return string.Empty;
                }

                var book = new CatalogBook
                {
                    GoogleBooksId = GetText("key"),
                    Title = GetText("title")
                };

                if (item.TryGetProperty("author_name", out var authors) &&
                    authors.ValueKind == JsonValueKind.Array)
                {
                    book.Author = string.Join(", ",
                        authors.EnumerateArray()
                            .Where(a => a.ValueKind == JsonValueKind.String)
                            .Select(a => a.GetString()));
                }

                if (item.TryGetProperty("first_publish_year", out var year) &&
                    year.TryGetInt32(out int publishYear))
                    book.Year = publishYear;

                if (item.TryGetProperty("subject", out var subjects) &&
                    subjects.ValueKind == JsonValueKind.Array &&
                    subjects.GetArrayLength() > 0)
                {
                    book.Genre = subjects[0].GetString() ?? "";
                }

                if (item.TryGetProperty("cover_i", out var cover) &&
                    cover.TryGetInt32(out int coverId))
                {
                    book.Thumbnail =
                        $"https://covers.openlibrary.org/b/id/{coverId}-M.jpg";
                }

                books.Add(book);
            }

            return books;
        }

        public async Task<List<CatalogBook>> GetPopularAsync(
            CancellationToken cancellationToken = default)
        {
            var queries = new[]
            {
                "subject:fantasy",
                "subject:science_fiction",
                "subject:classics"
            };

            var result = new List<CatalogBook>();

            foreach (var query in queries)
            {
                var books = await SearchAsync(query, cancellationToken);
                result.AddRange(books);
            }

            return RemoveDuplicates(result);
        }

        public async Task<List<CatalogBook>> GetRecommendationsAsync(
            IEnumerable<string> genres,
            CancellationToken cancellationToken = default)
        {
            var result = new List<CatalogBook>();

            var selectedGenres = genres
                .Where(g => !string.IsNullOrWhiteSpace(g))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Take(3);

            foreach (var genre in selectedGenres)
            {
                var books = await SearchAsync(
                    $"subject:{genre.Replace(" ", "_")}",
                    cancellationToken);

                result.AddRange(books);
            }

            return RemoveDuplicates(result);
        }

        private List<CatalogBook> RemoveDuplicates(
            IEnumerable<CatalogBook> books)
        {
            return books
                .Where(b => !string.IsNullOrWhiteSpace(b.Title))
                .GroupBy(b =>
                    $"{b.Title.Trim().ToLowerInvariant()}|{b.Author.Trim().ToLowerInvariant()}")
                .Select(g => g.First())
                .ToList();
        }
    }
}
