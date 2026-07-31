using System.Text.Json.Serialization;

namespace RecipeWeatherHub.Web.Models;

public sealed class WeatherApiResponse
{
    [JsonPropertyName("name")] public string City { get; set; } = string.Empty;
    [JsonPropertyName("main")] public WeatherMain? Main { get; set; }
    [JsonPropertyName("wind")] public Wind? Wind { get; set; }
    [JsonPropertyName("sys")] public WeatherSystem? System { get; set; }
    [JsonPropertyName("weather")] public List<WeatherCondition>? Conditions { get; set; }
    [JsonPropertyName("visibility")] public int Visibility { get; set; }
}
public sealed class WeatherMain { public double Temp { get; set; } public double Feels_like { get; set; } public int Humidity { get; set; } public int Pressure { get; set; } }
public sealed class Wind { public double Speed { get; set; } }
public sealed class WeatherSystem { public string Country { get; set; } = string.Empty; public long Sunrise { get; set; } public long Sunset { get; set; } }
public sealed class WeatherCondition { public string Description { get; set; } = string.Empty; public string Icon { get; set; } = string.Empty; }
