
using System;
using System.IO;
using System.Net.Http;
using System.Windows;
using BookTracker.Data;
using BookTrackerNew.Services;
using BookTrackerNew.ViewModels;
using BookTrackerNew.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace BookTrackerNew
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; }
        private ServiceProvider? _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            string databasePath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Database",
                "books.db");

            Directory.CreateDirectory(
                Path.GetDirectoryName(databasePath)!);

            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlite($"Data Source={databasePath}"));

            services.AddTransient<IBookService, BookService>();
            services.AddTransient<MainWindow>();
            services.AddTransient<MainViewModel>();
            services.AddSingleton<HttpClient>();
            services.AddTransient<CatalogService>();
            services.AddTransient<CatalogWindow>();
            _serviceProvider = services.BuildServiceProvider();
            ServiceProvider = _serviceProvider;

            using (var scope = _serviceProvider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.Migrate();
            }

            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}
