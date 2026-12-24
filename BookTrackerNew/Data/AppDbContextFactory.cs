
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.IO;

namespace BookTracker.Data
{
    public class AppDbContextFactory
        : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder =
                new DbContextOptionsBuilder<AppDbContext>();

            string databaseFolder = Path.Combine(
                Directory.GetCurrentDirectory(),
                "Database");

            Directory.CreateDirectory(databaseFolder);

            string databasePath = Path.Combine(
                databaseFolder,
                "books.db");

            optionsBuilder.UseSqlite(
                $"Data Source={databasePath}");

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
