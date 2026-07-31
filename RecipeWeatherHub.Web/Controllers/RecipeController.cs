using Microsoft.AspNetCore.Mvc;
using RecipeWeatherHub.Web.Interfaces;
using RecipeWeatherHub.Web.ViewModels;

namespace RecipeWeatherHub.Web.Controllers;
public class RecipeController(IRecipeService recipes, IFavoriteRepository favorites) : Controller
{
    public IActionResult Index() => View();
    [HttpGet]
    public async Task<IActionResult> Search(string query, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query) || query.Trim().Length < 2) return BadRequest(new { message = "Enter at least two characters to search recipes." });
        var result = await recipes.SearchAsync(query, cancellationToken);
        return PartialView("_RecipeResults", result.Select(x => new RecipeSearchResultViewModel(x.Id, x.Name, x.Category, x.Area, x.Thumbnail)));
    }
    public async Task<IActionResult> Details(string id, CancellationToken cancellationToken)
    {
        var recipe = await recipes.GetByIdAsync(id, cancellationToken); if (recipe is null) return NotFound();
        return View(new RecipeDetailsViewModel { Recipe = recipe, IsFavorite = await favorites.ExistsAsync(id) });
    }
}
