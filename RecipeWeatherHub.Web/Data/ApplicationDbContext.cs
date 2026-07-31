using Microsoft.EntityFrameworkCore;
using RecipeWeatherHub.Web.Models;

namespace RecipeWeatherHub.Web.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<FavoriteRecipe> FavoriteRecipes => Set<FavoriteRecipe>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<FavoriteRecipe>().HasIndex(x => x.RecipeId).IsUnique();
        modelBuilder.Entity<FavoriteRecipe>().Property(x => x.Name).HasMaxLength(200).IsRequired();
    }
}
