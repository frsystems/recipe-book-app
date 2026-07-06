using RecipesApi.Models;

namespace RecipesApi.DTO;

/// <summary>
/// Response shape for a recipe, with entity-to-DTO conversion.
/// </summary>
public class RecipeDto
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Ingredients { get; set; } = null!;
    public string Instructions { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

    public RecipeDto GetDTOFromRecipe(Recipe recipe)
    {
        return new RecipeDto
        {
            Id = recipe.Id,
            Title = recipe.Title,
            Description = recipe.Description,
            Ingredients = recipe.Ingredients,
            Instructions = recipe.Instructions,
            CreatedAt = recipe.CreatedAt,
        };
    }
}
