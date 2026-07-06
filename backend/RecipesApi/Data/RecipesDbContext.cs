using Microsoft.EntityFrameworkCore;
using RecipesApi.Models;

namespace RecipesApi.Data;

/// <summary>
/// EF Core DbContext for the Recipes in-memory database.
/// </summary>
public class RecipesDbContext : DbContext
{
    public virtual DbSet<Recipe> Recipes { get; set; } = null!;

    public RecipesDbContext()
    {
    }

    public RecipesDbContext(DbContextOptions<RecipesDbContext> options) : base(options)
    {
    }
}
