using CodingTestApi.Config;
using CodingTestApi.IServices;
using CodingTestApi.ModelDTO;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Diagnostics;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace CodingTestApi.Services;

public class ExternalWeatherService : IExternalWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ExternalWeatherService> _logger;

    public ExternalWeatherService(
        HttpClient httpClient,
        IConfiguration configuration,
        ILogger<ExternalWeatherService> logger)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<WeatherDto?> GetWeatherFromExternalApiAsync(string city)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            _logger.LogInformation("Fetching weather data from external API for city: {City}", city);

            var apiKey = ConfigEnvironment.OPENWEATHERMAP_API_KEY;
            var baseUrl = ConfigEnvironment.OPENWEATHERMAP_BASE_URL;

            if (string.IsNullOrEmpty(apiKey))
            {
                _logger.LogError("OpenWeatherMap API key is not configured");
                return null;
            }

            if (string.IsNullOrEmpty(baseUrl))
            {
                _logger.LogError("OpenWeatherMap base URL is not configured");
                return null;
            }

            var url = $"{baseUrl}/weather?q={city}&appid={apiKey}&units=metric";
            _logger.LogDebug("Calling external API: {BaseUrl}/weather?q={City}", baseUrl, city);

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "External API returned non-success status code: {StatusCode} for city: {City}. Elapsed: {ElapsedMs}ms",
                    response.StatusCode, city, stopwatch.ElapsedMilliseconds);
                return null;
            }

            var content = await response.Content.ReadAsStringAsync();
            _logger.LogDebug("Received response from external API for city: {City}, Content length: {Length}",
                city, content.Length);

            using (JsonDocument doc = JsonDocument.Parse(content))
            {
                var root = doc.RootElement;
                var main = root.GetProperty("main");
                var weather = root.GetProperty("weather")[0];

                var result = new WeatherDto
                {
                    City = city,
                    Temperature = (decimal)main.GetProperty("temp").GetDouble(),
                    Humidity = (decimal)main.GetProperty("humidity").GetInt32(),
                    Description = weather.GetProperty("description").GetString() ?? "Unknown",
                    LastUpdated = DateTime.UtcNow
                };

                _logger.LogInformation(
                    "Successfully fetched weather from external API for city: {City}, Temperature: {Temperature}°C, Humidity: {Humidity}%. Elapsed: {ElapsedMs}ms",
                    city, result.Temperature, result.Humidity, stopwatch.ElapsedMilliseconds);

                return result;
            }
        }
        catch (HttpRequestException httpEx)
        {
            _logger.LogError(httpEx,
                "HTTP request failed while fetching weather data for city: {City}. Elapsed: {ElapsedMs}ms",
                city, stopwatch.ElapsedMilliseconds);
            return null;
        }
        catch (JsonException jsonEx)
        {
            _logger.LogError(jsonEx,
                "JSON parsing failed for weather data for city: {City}. Elapsed: {ElapsedMs}ms",
                city, stopwatch.ElapsedMilliseconds);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Unexpected error occurred while fetching weather data for city: {City}. Elapsed: {ElapsedMs}ms",
                city, stopwatch.ElapsedMilliseconds);
            return null;
        }
        finally
        {
            stopwatch.Stop();
        }
    }
}