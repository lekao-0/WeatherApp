using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.IO;
using System.Timers;
using System.Windows;
using WeatherApp.Models;
using WeatherApp.Services;

namespace WeatherApp.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly IWeatherService _weatherService;
        private readonly System.Timers.Timer _autoRefreshTimer;
        private readonly ObservableCollection<string> _cities;
        private string _selectedCity = string.Empty;
        private CurrentWeatherResponse? _currentWeather;
        private ObservableCollection<DailyForecast> _dailyForecasts;
        private BitmapImage? _weatherIcon;
        private bool _isLoading;
        private string _statusMessage = string.Empty;
        private DateTime _lastUpdateTime;

        public MainViewModel(IWeatherService weatherService)
        {
            _weatherService = weatherService;
            _cities = new ObservableCollection<string>();
            _dailyForecasts = new ObservableCollection<DailyForecast>();
            
            // Добавляем города по умолчанию
            _cities.Add("Moscow");
            _cities.Add("Saint Petersburg");
            _cities.Add("London");
            _cities.Add("New York");
            _cities.Add("Tokyo");
            _cities.Add("Berlin");
            _cities.Add("Paris");
            _cities.Add("Rome");
            
            SelectedCity = "Moscow";
            
            // Команды
            AddCityCommand = new RelayCommand(parameter => AddCity(parameter), parameter => CanAddCity(parameter));
            RemoveCityCommand = new RelayCommand(parameter => RemoveCity(parameter), parameter => CanRemoveCity(parameter));
            RefreshCommand = new RelayCommand(async _ => await LoadWeatherDataAsync());
            
            // Настройка автоматического обновления каждые 30 минут
            _autoRefreshTimer = new System.Timers.Timer(30 * 60 * 1000);
            _autoRefreshTimer.Elapsed += async (sender, e) =>
            {
                await Application.Current.Dispatcher.InvokeAsync(async () =>
                {
                    await LoadWeatherDataAsync();
                });
            };
            _autoRefreshTimer.AutoReset = true;
            _autoRefreshTimer.Start();
        }

        public ObservableCollection<string> Cities => _cities;
        
        public string SelectedCity
        {
            get => _selectedCity;
            set
            {
                if (SetProperty(ref _selectedCity, value))
                {
                    _ = Task.Run(async () => await LoadWeatherDataAsync());
                }
            }
        }
        
        public CurrentWeatherResponse? CurrentWeather
        {
            get => _currentWeather;
            set => SetProperty(ref _currentWeather, value);
        }
        
        public ObservableCollection<DailyForecast> DailyForecasts
        {
            get => _dailyForecasts;
            set => SetProperty(ref _dailyForecasts, value);
        }
        
        public BitmapImage? WeatherIcon
        {
            get => _weatherIcon;
            set => SetProperty(ref _weatherIcon, value);
        }
        
        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }
        
        public string StatusMessage
        {
            get => _statusMessage;
            set => SetProperty(ref _statusMessage, value);
        }
        
        public DateTime LastUpdateTime
        {
            get => _lastUpdateTime;
            set => SetProperty(ref _lastUpdateTime, value);
        }
        
        public ICommand AddCityCommand { get; }
        public ICommand RemoveCityCommand { get; }
        public ICommand RefreshCommand { get; }

        private bool CanAddCity(object? parameter)
        {
            return parameter != null && !string.IsNullOrWhiteSpace(parameter.ToString()) && 
                   !_cities.Contains(parameter.ToString()!);
        }

        private void AddCity(object? parameter)
        {
            var newCity = parameter?.ToString();
            if (!string.IsNullOrWhiteSpace(newCity) && !_cities.Contains(newCity))
            {
                _cities.Add(newCity);
                SelectedCity = newCity;
                StatusMessage = $"Город {newCity} добавлен";
            }
        }

        private bool CanRemoveCity(object? parameter)
        {
            return parameter != null && _cities.Count > 1;
        }

        private void RemoveCity(object? parameter)
        {
            var cityToRemove = parameter?.ToString();
            if (cityToRemove != null && _cities.Contains(cityToRemove) && _cities.Count > 1)
            {
                _cities.Remove(cityToRemove);
                if (SelectedCity == cityToRemove)
                {
                    SelectedCity = _cities.FirstOrDefault() ?? string.Empty;
                }
                StatusMessage = $"Город {cityToRemove} удален";
            }
        }

        private async Task LoadWeatherDataAsync()
        {
            if (string.IsNullOrEmpty(SelectedCity))
                return;

            IsLoading = true;
            StatusMessage = "Загрузка данных...";

            try
            {
                var weather = await _weatherService.GetCurrentWeatherAsync(SelectedCity);
                if (weather != null)
                {
                    CurrentWeather = weather;
                    LastUpdateTime = DateTime.Now;
                    StatusMessage = $"Данные обновлены: {LastUpdateTime:HH:mm:ss}";
                    
                    if (weather.Weather != null && weather.Weather.Count > 0 && !string.IsNullOrEmpty(weather.Weather[0].Icon))
                    {
                        var iconData = await _weatherService.GetWeatherIconAsync(weather.Weather[0].Icon);
                        using (var stream = new MemoryStream(iconData))
                        {
                            var image = new BitmapImage();
                            image.BeginInit();
                            image.CacheOption = BitmapCacheOption.OnLoad;
                            image.StreamSource = stream;
                            image.EndInit();
                            WeatherIcon = image;
                        }
                    }
                }
                else
                {
                    StatusMessage = "Город не найден. Проверьте название.";
                }

                var forecast = await _weatherService.GetDailyForecastAsync(SelectedCity);
                DailyForecasts.Clear();
                foreach (var day in forecast)
                {
                    DailyForecasts.Add(day);
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"Ошибка: {ex.Message}";
            }
            finally
            {
                IsLoading = false;
            }
        }
    }
}