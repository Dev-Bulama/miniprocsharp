using RecipeWeatherHub.Web.Interfaces;
using RecipeWeatherHub.Web.Models;

namespace RecipeWeatherHub.Web.Services;
public class FavoriteService(IFavoriteRepository repository) : IFavoriteService
{
    public Task<IReadOnlyList<FavoriteRecipe>> GetAllAsync() => repository.GetAllAsync();
    public async Task<bool> AddAsync(MealDto meal)
    {
        if (await repository.ExistsAsync(meal.Id)) return false;
        await repository.AddAsync(new FavoriteRecipe { RecipeId = meal.Id, Name = meal.Name, Category = meal.Category, Thumbnail = meal.Thumbnail });
        await repository.SaveChangesAsync(); return true;
    }
    public async Task<bool> DeleteAsync(int id) { var favorite = await repository.GetByIdAsync(id); if (favorite is null) return false; await repository.DeleteAsync(favorite); await repository.SaveChangesAsync(); return true; }
}
