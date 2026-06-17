using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using WeatherApp.Models;

namespace WeatherApp.Services
{
    public interface IWeatherService
    {
        Task<CurrentWeatherResponse?> GetCurrentWeatherAsync(string city);
        Task<List<DailyForecast>> GetDailyForecastAsync(string city);
        Task<byte[]> GetWeatherIconAsync(string iconCode);
    }

    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private const string ApiKey = "394ea9599f9a49fec215fee87c4ed25c"; // Замените на ваш ключ
        private const string BaseUrl = "https://api.openweathermap.org/data/2.5";
        private const string IconBaseUrl = "https://openweathermap.org/img/w";

        public WeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<CurrentWeatherResponse?> GetCurrentWeatherAsync(string city)
        {
            var url = $"{BaseUrl}/weather?q={city}&appid={ApiKey}&units=metric&lang=ru";
            var response = await _httpClient.GetAsync(url);
            
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                return JsonSerializer.Deserialize<CurrentWeatherResponse>(json);
            }
            
            return null;
        }

        public async Task<List<DailyForecast>> GetDailyForecastAsync(string city)
        {
            var url = $"{BaseUrl}/forecast?q={city}&appid={ApiKey}&units=metric&lang=ru";
            var response = await _httpClient.GetAsync(url);
            
            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var forecast = JsonSerializer.Deserialize<ForecastResponse>(json);
                
                if (forecast?.List != null)
                {
                    var dailyForecasts = forecast.List
                        .GroupBy(item => DateTime.Parse(item.DtTxt).Date)
                        .Select(group => new DailyForecast
                        {
                            Date = group.Key,
                            MinTemp = group.Min(item => item.Main.TempMin),
                            MaxTemp = group.Max(item => item.Main.TempMax),
                            WeatherCondition = group.First().Weather?.FirstOrDefault()?.Description ?? "Неизвестно",
                            WeatherIcon = group.First().Weather?.FirstOrDefault()?.Icon ?? "01d",
                            Humidity = (int)group.Average(item => item.Main.Humidity),
                            WindSpeed = group.Average(item => item.Wind.Speed)
                        })
                        .Take(5)
                        .ToList();
                    
                    return dailyForecasts;
                }
            }
            
            return new List<DailyForecast>();
        }

        public async Task<byte[]> GetWeatherIconAsync(string iconCode)
        {
            var url = $"{IconBaseUrl}/{iconCode}.png";
            return await _httpClient.GetByteArrayAsync(url);
        }
    }
}