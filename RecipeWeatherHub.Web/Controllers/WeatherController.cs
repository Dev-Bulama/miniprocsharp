using Microsoft.AspNetCore.Mvc;
using RecipeWeatherHub.Web.Interfaces;

namespace RecipeWeatherHub.Web.Controllers;
public class WeatherController(IWeatherService weather) : Controller
{
    public IActionResult Index() => View();
    [HttpGet]
    public async Task<IActionResult> Search(string city, string units = "metric", CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(city) || city.Trim().Length < 2) return BadRequest(new { message = "Enter at least two characters for a city." });
        var result = await weather.GetCurrentAsync(city, units == "imperial" ? "imperial" : "metric", cancellationToken);
        if (result is null) return NotFound(new { message = "Weather data is currently unavailable for that city. Please try again later." });
        return PartialView("_WeatherCard", result);
    }
}
