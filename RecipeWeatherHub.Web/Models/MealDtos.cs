using System.Text.Json.Serialization;

namespace RecipeWeatherHub.Web.Models;

public sealed class MealSearchResponse { [JsonPropertyName("meals")] public List<MealDto>? Meals { get; set; } }
public sealed class MealDto
{
    [JsonPropertyName("idMeal")] public string Id { get; set; } = string.Empty;
    [JsonPropertyName("strMeal")] public string Name { get; set; } = string.Empty;
    [JsonPropertyName("strCategory")] public string? Category { get; set; }
    [JsonPropertyName("strArea")] public string? Area { get; set; }
    [JsonPropertyName("strMealThumb")] public string? Thumbnail { get; set; }
    [JsonPropertyName("strInstructions")] public string? Instructions { get; set; }
    [JsonPropertyName("strYoutube")] public string? YoutubeUrl { get; set; }
    [JsonPropertyName("strTags")] public string? Tags { get; set; }
    [JsonExtensionData] public Dictionary<string, System.Text.Json.JsonElement>? Extra { get; set; }
    public IEnumerable<Ingredient> Ingredients => Enumerable.Range(1, 20).Select(i => new Ingredient(Get($"strIngredient{i}"), Get($"strMeasure{i}"))).Where(x => !string.IsNullOrWhiteSpace(x.Name));
    private string? Get(string key) => Extra is not null && Extra.TryGetValue(key, out var item) ? item.GetString() : null;
}
public record Ingredient(string? Name, string? Measure);
