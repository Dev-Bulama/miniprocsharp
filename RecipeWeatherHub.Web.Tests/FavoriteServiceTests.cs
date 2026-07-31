using RecipeWeatherHub.Web.Interfaces;
using RecipeWeatherHub.Web.Models;
using RecipeWeatherHub.Web.Services;

namespace RecipeWeatherHub.Web.Tests;

public class FavoriteServiceTests
{
    private sealed class FakeFavoriteRepository : IFavoriteRepository
    {
        private readonly List<FavoriteRecipe> _favorites = [];
        private int _nextId = 1;

        public Task<IReadOnlyList<FavoriteRecipe>> GetAllAsync() =>
            Task.FromResult<IReadOnlyList<FavoriteRecipe>>(_favorites);

        public Task<FavoriteRecipe?> GetByIdAsync(int id) =>
            Task.FromResult(_favorites.FirstOrDefault(f => f.Id == id));

        public Task<bool> ExistsAsync(string recipeId) =>
            Task.FromResult(_favorites.Any(f => f.RecipeId == recipeId));

        public Task AddAsync(FavoriteRecipe favorite)
        {
            favorite.Id = _nextId++;
            _favorites.Add(favorite);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(FavoriteRecipe favorite)
        {
            _favorites.Remove(favorite);
            return Task.CompletedTask;
        }

        public Task SaveChangesAsync() => Task.CompletedTask;
    }

    [Fact]
    public async Task AddAsync_ReturnsTrue_WhenNotAlreadyFavorited()
    {
        var service = new FavoriteService(new FakeFavoriteRepository());
        var meal = new MealDto { Id = "52977", Name = "Corba" };

        var added = await service.AddAsync(meal);

        Assert.True(added);
        Assert.Single(await service.GetAllAsync());
    }

    [Fact]
    public async Task AddAsync_ReturnsFalse_WhenAlreadyFavorited()
    {
        var service = new FavoriteService(new FakeFavoriteRepository());
        var meal = new MealDto { Id = "52977", Name = "Corba" };
        await service.AddAsync(meal);

        var addedAgain = await service.AddAsync(meal);

        Assert.False(addedAgain);
        Assert.Single(await service.GetAllAsync());
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenFavoriteDoesNotExist()
    {
        var service = new FavoriteService(new FakeFavoriteRepository());

        var deleted = await service.DeleteAsync(999);

        Assert.False(deleted);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsTrue_AndRemovesFavorite_WhenItExists()
    {
        var service = new FavoriteService(new FakeFavoriteRepository());
        var meal = new MealDto { Id = "52977", Name = "Corba" };
        await service.AddAsync(meal);
        var saved = (await service.GetAllAsync()).Single();

        var deleted = await service.DeleteAsync(saved.Id);

        Assert.True(deleted);
        Assert.Empty(await service.GetAllAsync());
    }
}
