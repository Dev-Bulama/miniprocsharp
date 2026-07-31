using System.ComponentModel.DataAnnotations;
using RecipeWeatherHub.Web.Models;

namespace RecipeWeatherHub.Web.ViewModels;

public class DashboardViewModel
{
    [Required, MinLength(2)] public string RecipeQuery { get; set; } = string.Empty;
    [Required, MinLength(2)] public string City { get; set; } = string.Empty;
}
public record RecipeSearchResultViewModel(string Id, string Name, string? Category, string? Area, string? Thumbnail);
public class RecipeDetailsViewModel { public MealDto Recipe { get; init; } = new(); public bool IsFavorite { get; init; } }
public class WeatherViewModel
{
    public string City { get; init; } = string.Empty; public string Country { get; init; } = string.Empty;
    public double Temperature { get; init; } public double FeelsLike { get; init; } public int Humidity { get; init; }
    public double WindSpeed { get; init; } public int Pressure { get; init; } public int Visibility { get; init; }
    public string Description { get; init; } = string.Empty; public string Icon { get; init; } = string.Empty;
    public DateTime Sunrise { get; init; } public DateTime Sunset { get; init; }
}
