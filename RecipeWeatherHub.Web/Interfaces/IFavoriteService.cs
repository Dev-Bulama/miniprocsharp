using RecipeWeatherHub.Web.Models;

namespace RecipeWeatherHub.Web.Interfaces;

public interface IFavoriteService { Task<IReadOnlyList<FavoriteRecipe>> GetAllAsync(); Task<bool> AddAsync(MealDto meal); Task<bool> DeleteAsync(int id); }
