using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RecipesApi.Data;
using RecipesApi.DTO;
using RecipesApi.Models;
using RecipesApi.Service;

namespace RecipesApi.Tests.Service;

public class RecipeServiceTests
{
    private static RecipesDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<RecipesDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
        return new RecipesDbContext(options);
    }

    private static RecipeService CreateService(RecipesDbContext context) =>
        new(context, Mock.Of<ILogger<RecipeService>>());

    [Fact]
    public async Task GetAll_RecipesExist_ReturnsAllDtos()
    {
        using var context = CreateContext();
        context.Recipes.AddRange(
            new Recipe { Title = "Pasta", Description = "D1", Ingredients = "I1", Instructions = "Ins1", CreatedAt = DateTime.UtcNow },
            new Recipe { Title = "Salad", Description = "D2", Ingredients = "I2", Instructions = "Ins2", CreatedAt = DateTime.UtcNow });
        await context.SaveChangesAsync();

        var service = CreateService(context);
        var result = await service.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.Contains(result, r => r.Title == "Pasta");
        Assert.Contains(result, r => r.Title == "Salad");
    }

    [Fact]
    public async Task GetAll_ReturnsRecipesNewestFirst()
    {
        using var context = CreateContext();
        context.Recipes.AddRange(
            new Recipe { Title = "Older", Description = "D", Ingredients = "I", Instructions = "Ins", CreatedAt = new DateTime(2021, 1, 1) },
            new Recipe { Title = "Newest", Description = "D", Ingredients = "I", Instructions = "Ins", CreatedAt = new DateTime(2024, 6, 1) },
            new Recipe { Title = "Middle", Description = "D", Ingredients = "I", Instructions = "Ins", CreatedAt = new DateTime(2022, 3, 1) });
        await context.SaveChangesAsync();

        var service = CreateService(context);
        var result = await service.GetAllAsync();

        Assert.Equal("Newest", result[0].Title);
        Assert.Equal("Middle", result[1].Title);
        Assert.Equal("Older", result[2].Title);
    }

    [Fact]
    public async Task GetById_RecipeExists_ReturnsDto()
    {
        using var context = CreateContext();
        var recipe = new Recipe { Title = "Soup", Description = "D", Ingredients = "I", Instructions = "Ins", CreatedAt = DateTime.UtcNow };
        context.Recipes.Add(recipe);
        await context.SaveChangesAsync();

        var service = CreateService(context);
        var result = await service.GetByIdAsync(recipe.Id);

        Assert.NotNull(result);
        Assert.Equal("Soup", result!.Title);
        Assert.Equal(recipe.Id, result.Id);
    }

    [Fact]
    public async Task GetById_RecipeNotFound_ReturnsNull()
    {
        using var context = CreateContext();
        var service = CreateService(context);

        var result = await service.GetByIdAsync(9999);

        Assert.Null(result);
    }

    [Fact]
    public async Task Create_ValidRequest_ReturnsDto()
    {
        using var context = CreateContext();
        var service = CreateService(context);
        var request = new RecipeCreateRequest
        {
            Title = "Tacos",
            Description = "Mexican street food",
            Ingredients = "Tortillas, beef, salsa",
            Instructions = "Cook beef. Fill tortillas.",
        };

        var result = await service.CreateAsync(request);

        Assert.NotNull(result);
        Assert.Equal("Tacos", result.Title);
        Assert.True(result.Id > 0);
        Assert.Equal(1, await context.Recipes.CountAsync());
    }

    [Fact]
    public async Task Update_RecipeExists_ReturnsUpdatedDto()
    {
        using var context = CreateContext();
        var recipe = new Recipe { Title = "Old Title", Description = "D", Ingredients = "I", Instructions = "Ins", CreatedAt = DateTime.UtcNow };
        context.Recipes.Add(recipe);
        await context.SaveChangesAsync();

        var service = CreateService(context);
        var request = new RecipeCreateRequest
        {
            Title = "New Title",
            Description = "New Desc",
            Ingredients = "New Ingredients",
            Instructions = "New Instructions",
        };

        var result = await service.UpdateAsync(recipe.Id, request);

        Assert.NotNull(result);
        Assert.Equal("New Title", result!.Title);
        Assert.Equal("New Desc", result.Description);
    }

    [Fact]
    public async Task Update_RecipeNotFound_ReturnsNull()
    {
        using var context = CreateContext();
        var service = CreateService(context);
        var request = new RecipeCreateRequest { Title = "X", Description = "X", Ingredients = "X", Instructions = "X" };

        var result = await service.UpdateAsync(9999, request);

        Assert.Null(result);
    }

    [Fact]
    public async Task Delete_RecipeExists_ReturnsTrue()
    {
        using var context = CreateContext();
        var recipe = new Recipe { Title = "To Delete", Description = "D", Ingredients = "I", Instructions = "Ins", CreatedAt = DateTime.UtcNow };
        context.Recipes.Add(recipe);
        await context.SaveChangesAsync();

        var service = CreateService(context);
        var result = await service.DeleteAsync(recipe.Id);

        Assert.True(result);
        Assert.Equal(0, await context.Recipes.CountAsync());
    }

    [Fact]
    public async Task Delete_RecipeNotFound_ReturnsFalse()
    {
        using var context = CreateContext();
        var service = CreateService(context);

        var result = await service.DeleteAsync(9999);

        Assert.False(result);
    }
}
