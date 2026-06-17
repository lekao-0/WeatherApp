using System;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using WeatherApp.Services;
using WeatherApp.ViewModels;

namespace WeatherApp
{
    public partial class App : Application
    {
        private IServiceProvider? _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            
            var services = new ServiceCollection();
            ConfigureServices(services);
            _serviceProvider = services.BuildServiceProvider();
            
            var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Регистрация HttpClient
            services.AddHttpClient();
            
            // Регистрация сервисов
            services.AddSingleton<IWeatherService, WeatherService>();
            
            // Регистрация ViewModels
            services.AddTransient<MainViewModel>();
            
            // Регистрация Views
            services.AddTransient<MainWindow>();
        }
    }
}