using CodingTestApi.IRepository;
using CodingTestApi.IServices;
using CodingTestApi.ModelDTO;
using CodingTestApi.Models;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;
using System.Threading.Tasks;

namespace CodingTestApi.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly IWeatherRepository _repository;
        private readonly ILogger<WeatherService> _logger;

        public WeatherService(IWeatherRepository repository, ILogger<WeatherService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<WeatherDto> GetWeatherApiAsync(string city)
        {
            var stopwatch = Stopwatch.StartNew();

            try
            {
                _logger.LogInformation("GetWeatherApiAsync called for city: {City}", city);

                if (string.IsNullOrWhiteSpace(city))
                {
                    _logger.LogWarning("GetWeatherApiAsync called with empty city name");
                    return null;
                }

                var weather = await _repository.GetByCityAsync(city);

                if (weather == null)
                {
                    _logger.LogWarning("Weather data not found for city: {City}. Elapsed: {ElapsedMs}ms",
                        city, stopwatch.ElapsedMilliseconds);
                    return null;
                }

                var result = MapToDto(weather);

                _logger.LogInformation(
                    "Successfully retrieved weather for city: {City}, Temperature: {Temperature}°C, Humidity: {Humidity}%. Elapsed: {ElapsedMs}ms",
                    city, weather.temperature, weather.humidity, stopwatch.ElapsedMilliseconds);

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Error occurred while getting weather data for city: {City}. Elapsed: {ElapsedMs}ms",
                    city, stopwatch.ElapsedMilliseconds);
                throw;
            }
            finally
            {
                stopwatch.Stop();
            }
        }

        private WeatherDto MapToDto(weather weather)
        {
            _logger.LogDebug("Mapping weather entity to DTO for city: {City}", weather.city);

            return new WeatherDto
            {
                City = weather.city,
                Temperature = weather.temperature,
                Humidity = weather.humidity,
                Description = weather.description,
                LastUpdated = weather.last_updated ?? DateTime.UtcNow
            };
        }
    }
}