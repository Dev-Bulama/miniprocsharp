using Microsoft.EntityFrameworkCore;
using RecipeWeatherHub.Web.Data;
using RecipeWeatherHub.Web.Interfaces;
using RecipeWeatherHub.Web.Models;

namespace RecipeWeatherHub.Web.Repositories;
public class FavoriteRepository(ApplicationDbContext context) : IFavoriteRepository
{
    public async Task<IReadOnlyList<FavoriteRecipe>> GetAllAsync() => await context.FavoriteRecipes.AsNoTracking().OrderByDescending(x => x.DateSaved).ToListAsync();
    public Task<FavoriteRecipe?> GetByIdAsync(int id) => context.FavoriteRecipes.FindAsync(id).AsTask();
    public Task<bool> ExistsAsync(string recipeId) => context.FavoriteRecipes.AnyAsync(x => x.RecipeId == recipeId);
    public Task AddAsync(FavoriteRecipe favorite) => context.FavoriteRecipes.AddAsync(favorite).AsTask();
    public Task DeleteAsync(FavoriteRecipe favorite) { context.FavoriteRecipes.Remove(favorite); return Task.CompletedTask; }
    public Task SaveChangesAsync() => context.SaveChangesAsync();
}
