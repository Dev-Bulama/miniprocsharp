using Microsoft.AspNetCore.Mvc;
using RecipeWeatherHub.Web.ViewModels;

namespace RecipeWeatherHub.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View(new DashboardViewModel());

    public IActionResult About() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View();
}
