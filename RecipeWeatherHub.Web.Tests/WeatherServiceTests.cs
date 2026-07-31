using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using RecipeWeatherHub.Web.Services;

namespace RecipeWeatherHub.Web.Tests;

public class WeatherServiceTests
{
    private static WeatherService CreateService(string? apiKey)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(apiKey is null ? [] : new Dictionary<string, string?> { ["WeatherApiKey"] = apiKey })
            .Build();
        var client = new HttpClient { BaseAddress = new Uri("https://api.openweathermap.org/data/2.5/") };
        return new WeatherService(client, configuration, new MemoryCache(new MemoryCacheOptions()), NullLogger<WeatherService>.Instance);
    }

    [Fact]
    public async Task GetCurrentAsync_ReturnsNull_WhenApiKeyMissing()
    {
        var service = CreateService(apiKey: null);

        var result = await service.GetCurrentAsync("London", "metric");

        Assert.Null(result);
    }

    [Fact]
    public async Task GetCurrentAsync_ReturnsNull_WhenApiKeyIsPlaceholder()
    {
        var service = CreateService("YOUR_OPENWEATHER_API_KEY");

        var result = await service.GetCurrentAsync("London", "metric");

        Assert.Null(result);
    }
}
