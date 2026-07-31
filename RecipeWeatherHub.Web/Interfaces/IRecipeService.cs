using RecipeWeatherHub.Web.Models;

namespace RecipeWeatherHub.Web.Interfaces;
public interface IRecipeService { Task<IReadOnlyList<MealDto>> SearchAsync(string query, CancellationToken cancellationToken = default); Task<MealDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default); }
