namespace RecipesApi.DTO;

public class RecipeCreateRequest
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Ingredients { get; set; } = null!;
    public string Instructions { get; set; } = null!;
}
