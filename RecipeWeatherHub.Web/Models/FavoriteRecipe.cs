using System.ComponentModel.DataAnnotations;

namespace RecipeWeatherHub.Web.Models;

public class FavoriteRecipe
{
    public int Id { get; set; }
    [Required] public string RecipeId { get; set; } = string.Empty;
    [Required] public string Name { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? Thumbnail { get; set; }
    public DateTime DateSaved { get; set; } = DateTime.UtcNow;
}
