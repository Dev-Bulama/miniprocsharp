using Microsoft.AspNetCore.Mvc;
using RecipeWeatherHub.Web.Interfaces;

namespace RecipeWeatherHub.Web.Controllers;
public class FavoriteController(IFavoriteService favorites, IRecipeService recipes) : Controller
{
    public async Task<IActionResult> Index() => View(await favorites.GetAllAsync());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(string recipeId, CancellationToken cancellationToken)
    {
        var recipe = await recipes.GetByIdAsync(recipeId, cancellationToken); if (recipe is null) return NotFound();
        TempData["Toast"] = await favorites.AddAsync(recipe) ? "Recipe saved to favorites." : "This recipe is already in favorites.";
        return RedirectToAction("Details", "Recipe", new { id = recipeId });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id) { await favorites.DeleteAsync(id); TempData["Toast"] = "Favorite removed."; return RedirectToAction(nameof(Index)); }
}
