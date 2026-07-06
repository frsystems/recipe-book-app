namespace RecipesApi.Models;

/// <summary>
/// Represents a recipe stored in the database.
/// </summary>
public class Recipe
{
    public int Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Ingredients { get; set; } = null!;
    public string Instructions { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
}
