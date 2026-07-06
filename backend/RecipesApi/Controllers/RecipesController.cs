using Microsoft.AspNetCore.Mvc;
using RecipesApi.DTO;
using RecipesApi.Service;

namespace RecipesApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RecipesController : ControllerBase
{
    private readonly RecipeService _recipeService;
    private readonly ILogger<RecipesController> _logger;

    public RecipesController(RecipeService recipeService, ILogger<RecipesController> logger)
    {
        _recipeService = recipeService;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var recipes = await _recipeService.GetAllAsync(ct);
        return Ok(recipes);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var recipe = await _recipeService.GetByIdAsync(id, ct);
        if (recipe == null) return NotFound();
        return Ok(recipe);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] RecipeCreateRequest request, CancellationToken ct)
    {
        var created = await _recipeService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] RecipeCreateRequest request, CancellationToken ct)
    {
        var updated = await _recipeService.UpdateAsync(id, request, ct);
        if (updated == null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var deleted = await _recipeService.DeleteAsync(id, ct);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
