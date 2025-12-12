using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PodcastPlatform.Core.Interfaces;
using PodcastPlatform.Infrastructure.Data;
using PodcastPlatform.Infrastructure.Repositories;
using PodcastPlatform.Infrastructure.Services;
using PodcastPlatform.WPF.ViewModels;
using PodcastPlatform.WPF.Views;
using System;
using System.IO;
using System.Windows;

namespace PodcastPlatform.WPF
{
    public partial class App : Application
    {
        private ServiceProvider _serviceProvider;
        private IConfiguration _configuration;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var builder = new ConfigurationBuilder()
                            .SetBasePath(Directory.GetCurrentDirectory())
                            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                            .AddUserSecrets<App>();

            _configuration = builder.Build();

            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();

            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Регистрация конфигурации
            services.AddSingleton<IConfiguration>(_configuration);

            // Регистрация DbContext
            var connectionString = _configuration.GetConnectionString("DefaultConnection")
                ?? "Host=localhost;Database=podcast_platform;Username=postgres;Password=postgres";

            services.AddDbContext<PodcastDbContext>(options =>
            {
                options.UseNpgsql(connectionString);
                options.EnableSensitiveDataLogging();
            });

            // Регистрация репозиториев
            services.AddScoped<UserRepository>();
            services.AddScoped<PodcastRepository>();
            services.AddScoped<EpisodeRepository>();

            // Регистрация сервисов
            services.AddSingleton<IAudioService, NAudioService>();
            services.AddSingleton<FileStorageService>();
            services.AddSingleton<IPublicationService, PublicationService>();

            // Регистрация ViewModels
            services.AddTransient<MainViewModel>();
            services.AddTransient<AudioEditorViewModel>();
            services.AddTransient<EpisodeListViewModel>();

            // Регистрация Views
            services.AddSingleton<MainWindow>();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _serviceProvider?.Dispose();
            base.OnExit(e);
        }
    }
}