using Microsoft.EntityFrameworkCore;
using RecipesApi.Data;
using RecipesApi.DTO;
using RecipesApi.Models;

namespace RecipesApi.Service;

/// <summary>
/// Handles CRUD operations for recipes against the in-memory database.
/// </summary>
public class RecipeService
{
    private readonly RecipesDbContext _context;
    private readonly ILogger<RecipeService>? _logger;

    public RecipeService()
    {
        _context = new RecipesDbContext();
    }

    public RecipeService(RecipesDbContext context, ILogger<RecipeService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public virtual async Task<List<RecipeDto>> GetAllAsync(CancellationToken ct = default)
    {
        var recipes = await _context.Recipes.ToListAsync(ct);
        var dto = new RecipeDto();
        var result = recipes.Select(r => dto.GetDTOFromRecipe(r)).ToList();
        _logger?.LogInformation("Retrieved {Count} recipes", result.Count);
        return result;
    }

    public virtual async Task<RecipeDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var recipe = await _context.Recipes.FindAsync(new object[] { id }, ct);
        if (recipe == null)
        {
            _logger?.LogDebug("Recipe {Id} not found", id);
            return null;
        }

        return new RecipeDto().GetDTOFromRecipe(recipe);
    }

    public virtual async Task<RecipeDto> CreateAsync(RecipeCreateRequest request, CancellationToken ct = default)
    {
        var recipe = new Recipe
        {
            Title = request.Title,
            Description = request.Description,
            Ingredients = request.Ingredients,
            Instructions = request.Instructions,
            CreatedAt = DateTime.UtcNow,
        };

        _context.Recipes.Add(recipe);
        await _context.SaveChangesAsync(ct);

        _logger?.LogInformation("Created recipe {Id} — {Title}", recipe.Id, recipe.Title);
        return new RecipeDto().GetDTOFromRecipe(recipe);
    }

    public virtual async Task<RecipeDto?> UpdateAsync(int id, RecipeCreateRequest request, CancellationToken ct = default)
    {
        var recipe = await _context.Recipes.FindAsync(new object[] { id }, ct);
        if (recipe == null)
        {
            _logger?.LogDebug("Update skipped — recipe {Id} not found", id);
            return null;
        }

        recipe.Title = request.Title;
        recipe.Description = request.Description;
        recipe.Ingredients = request.Ingredients;
        recipe.Instructions = request.Instructions;

        _logger?.LogInformation("Updated recipe {Id} — {Title}", recipe.Id, recipe.Title);
        return new RecipeDto().GetDTOFromRecipe(recipe);
    }

    public virtual async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var recipe = await _context.Recipes.FindAsync(new object[] { id }, ct);
        if (recipe != null)
        {
            _context.Recipes.Remove(recipe);
            await _context.SaveChangesAsync(ct);
            _logger?.LogInformation("Deleted recipe {Id}", id);
        }

        return true;
    }
}
