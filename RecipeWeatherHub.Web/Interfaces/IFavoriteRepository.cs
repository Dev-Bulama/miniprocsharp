using RecipeWeatherHub.Web.Models;

namespace RecipeWeatherHub.Web.Interfaces;
public interface IFavoriteRepository { Task<IReadOnlyList<FavoriteRecipe>> GetAllAsync(); Task<FavoriteRecipe?> GetByIdAsync(int id); Task<bool> ExistsAsync(string recipeId); Task AddAsync(FavoriteRecipe favorite); Task DeleteAsync(FavoriteRecipe favorite); Task SaveChangesAsync(); }
