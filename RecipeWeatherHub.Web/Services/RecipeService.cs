using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using RecipeWeatherHub.Web.Interfaces;
using RecipeWeatherHub.Web.Models;

namespace RecipeWeatherHub.Web.Services;
public class RecipeService(HttpClient client, IMemoryCache cache, ILogger<RecipeService> logger) : IRecipeService
{
    public async Task<IReadOnlyList<MealDto>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        var key = $"recipe-search:{query.Trim().ToLowerInvariant()}";
        if (cache.TryGetValue(key, out IReadOnlyList<MealDto>? cached)) return cached!;
        try
        {
            var response = await client.GetFromJsonAsync<MealSearchResponse>($"search.php?s={Uri.EscapeDataString(query)}", cancellationToken);
            var meals = (IReadOnlyList<MealDto>)(response?.Meals ?? []);
            cache.Set(key, meals, TimeSpan.FromMinutes(10)); return meals;
        }
        catch (HttpRequestException exception) { logger.LogWarning(exception, "MealDB search failed for {Query}", query); return []; }
        catch (JsonException exception) { logger.LogWarning(exception, "MealDB search response for {Query} could not be parsed", query); return []; }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) { logger.LogWarning("MealDB search for {Query} timed out", query); return []; }
    }
    public async Task<MealDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        if (cache.TryGetValue($"recipe:{id}", out MealDto? cached)) return cached;
        try { var result = await client.GetFromJsonAsync<MealSearchResponse>($"lookup.php?i={Uri.EscapeDataString(id)}", cancellationToken); var meal = result?.Meals?.FirstOrDefault(); if (meal is not null) cache.Set($"recipe:{id}", meal, TimeSpan.FromHours(1)); return meal; }
        catch (HttpRequestException exception) { logger.LogWarning(exception, "MealDB details failed for {Id}", id); return null; }
        catch (JsonException exception) { logger.LogWarning(exception, "MealDB details response for {Id} could not be parsed", id); return null; }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) { logger.LogWarning("MealDB details lookup for {Id} timed out", id); return null; }
    }
}
