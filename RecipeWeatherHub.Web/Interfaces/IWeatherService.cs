using RecipeWeatherHub.Web.ViewModels;

namespace RecipeWeatherHub.Web.Interfaces;
public interface IWeatherService { Task<WeatherViewModel?> GetCurrentAsync(string city, string units, CancellationToken cancellationToken = default); }
