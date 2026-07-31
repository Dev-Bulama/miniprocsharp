using System.Text.Json;
using RecipeWeatherHub.Web.Models;

namespace RecipeWeatherHub.Web.Tests;

public class MealDtoTests
{
    [Fact]
    public void Ingredients_SkipsBlankEntries_AndPreservesOrder()
    {
        var json = """
        {
            "idMeal": "1",
            "strMeal": "Test Meal",
            "strIngredient1": "Chicken",
            "strMeasure1": "1 lb",
            "strIngredient2": "",
            "strMeasure2": "",
            "strIngredient3": "Salt",
            "strMeasure3": "to taste"
        }
        """;

        var meal = JsonSerializer.Deserialize<MealDto>(json)!;

        Assert.Equal(
            [("Chicken", "1 lb"), ("Salt", "to taste")],
            meal.Ingredients.Select(i => (i.Name, i.Measure)));
    }

    [Fact]
    public void Ingredients_ReturnsEmpty_WhenNoIngredientFields()
    {
        var meal = JsonSerializer.Deserialize<MealDto>("""{"idMeal":"1","strMeal":"Test"}""")!;

        Assert.Empty(meal.Ingredients);
    }
}
