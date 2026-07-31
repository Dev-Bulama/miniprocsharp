using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using RecipeWeatherHub.Web.Interfaces;
using RecipeWeatherHub.Web.Models;
using RecipeWeatherHub.Web.ViewModels;

namespace RecipeWeatherHub.Web.Services;
public class WeatherService(HttpClient client, IConfiguration configuration, IMemoryCache cache, ILogger<WeatherService> logger) : IWeatherService
{
    public async Task<WeatherViewModel?> GetCurrentAsync(string city, string units, CancellationToken cancellationToken = default)
    {
        var apiKey = configuration["WeatherApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey) || apiKey == "YOUR_OPENWEATHER_API_KEY") return null;
        var key = $"weather:{city.Trim().ToLowerInvariant()}:{units}";
        if (cache.TryGetValue(key, out WeatherViewModel? cached)) return cached;
        try
        {
            var data = await client.GetFromJsonAsync<WeatherApiResponse>($"weather?q={Uri.EscapeDataString(city)}&units={units}&appid={apiKey}", cancellationToken);
            if (data?.Main is null || data.System is null) return null;
            var condition = data.Conditions?.FirstOrDefault();
            var result = new WeatherViewModel { City = data.City, Country = data.System.Country, Temperature = data.Main.Temp, FeelsLike = data.Main.Feels_like, Humidity = data.Main.Humidity, Pressure = data.Main.Pressure, WindSpeed = data.Wind?.Speed ?? 0, Visibility = data.Visibility, Description = condition?.Description ?? "Unknown", Icon = condition?.Icon ?? "", Sunrise = DateTimeOffset.FromUnixTimeSeconds(data.System.Sunrise).LocalDateTime, Sunset = DateTimeOffset.FromUnixTimeSeconds(data.System.Sunset).LocalDateTime };
            cache.Set(key, result, TimeSpan.FromMinutes(10)); return result;
        }
        catch (HttpRequestException exception) { logger.LogWarning(exception, "Weather lookup failed for {City}", city); return null; }
        catch (JsonException exception) { logger.LogWarning(exception, "Weather response for {City} could not be parsed", city); return null; }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) { logger.LogWarning("Weather lookup for {City} timed out", city); return null; }
    }
}
