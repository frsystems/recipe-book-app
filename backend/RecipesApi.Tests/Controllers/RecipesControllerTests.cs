using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using RecipesApi.Controllers;
using RecipesApi.Data;
using RecipesApi.DTO;
using RecipesApi.Service;

namespace RecipesApi.Tests.Controllers;

public class RecipesControllerTests
{
    private readonly Mock<RecipeService> _recipeService = new();

    private RecipesController CreateController() =>
        new(_recipeService.Object, Mock.Of<ILogger<RecipesController>>());

    [Fact]
    public async Task GetAll_ServiceReturnsRecipes_ReturnsOkWithList()
    {
        var recipes = new List<RecipeDto>
        {
            new() { Id = 1, Title = "Pasta", Description = "D1", Ingredients = "I1", Instructions = "Ins1", CreatedAt = DateTime.UtcNow },
            new() { Id = 2, Title = "Salad", Description = "D2", Ingredients = "I2", Instructions = "Ins2", CreatedAt = DateTime.UtcNow },
        };
        _recipeService.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(recipes);

        var controller = CreateController();
        var result = await controller.GetAll(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(recipes, ok.Value);
    }

    [Fact]
    public async Task GetAll_ServiceReturnsEmptyList_ReturnsOkWithEmptyList()
    {
        _recipeService.Setup(s => s.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync([]);

        var controller = CreateController();
        var result = await controller.GetAll(CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        var list = Assert.IsType<List<RecipeDto>>(ok.Value);
        Assert.Empty(list);
    }

    [Fact]
    public async Task GetById_RecipeExists_ReturnsOkWithDto()
    {
        var dto = new RecipeDto { Id = 5, Title = "Soup", Description = "D", Ingredients = "I", Instructions = "Ins", CreatedAt = DateTime.UtcNow };
        _recipeService.Setup(s => s.GetByIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(dto);

        var controller = CreateController();
        var result = await controller.GetById(5, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(dto, ok.Value);
    }

    [Fact]
    public async Task GetById_RecipeNotFound_ReturnsNotFound()
    {
        _recipeService.Setup(s => s.GetByIdAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync((RecipeDto?)null);

        var controller = CreateController();
        var result = await controller.GetById(99, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Create_ValidRequest_ReturnsCreatedAtActionWithDto()
    {
        var request = new RecipeCreateRequest { Title = "Tacos", Description = "Mexican", Ingredients = "Tortillas", Instructions = "Cook" };
        var created = new RecipeDto { Id = 7, Title = "Tacos", Description = "Mexican", Ingredients = "Tortillas", Instructions = "Cook", CreatedAt = DateTime.UtcNow };
        _recipeService.Setup(s => s.CreateAsync(request, It.IsAny<CancellationToken>())).ReturnsAsync(created);

        var controller = CreateController();
        var result = await controller.Create(request, CancellationToken.None);

        var createdAt = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(controller.GetById), createdAt.ActionName);
        Assert.Equal(7, createdAt.RouteValues!["id"]);
        Assert.Same(created, createdAt.Value);
    }

    [Fact]
    public async Task Update_RecipeExists_ReturnsOkWithUpdatedDto()
    {
        var request = new RecipeCreateRequest { Title = "New Title", Description = "New Desc", Ingredients = "New I", Instructions = "New Ins" };
        var updated = new RecipeDto { Id = 3, Title = "New Title", Description = "New Desc", Ingredients = "New I", Instructions = "New Ins", CreatedAt = DateTime.UtcNow };
        _recipeService.Setup(s => s.UpdateAsync(3, request, It.IsAny<CancellationToken>())).ReturnsAsync(updated);

        var controller = CreateController();
        var result = await controller.Update(3, request, CancellationToken.None);

        var ok = Assert.IsType<OkObjectResult>(result);
        Assert.Same(updated, ok.Value);
    }

    [Fact]
    public async Task Update_RecipeNotFound_ReturnsNotFound()
    {
        var request = new RecipeCreateRequest { Title = "X", Description = "X", Ingredients = "X", Instructions = "X" };
        _recipeService.Setup(s => s.UpdateAsync(99, request, It.IsAny<CancellationToken>())).ReturnsAsync((RecipeDto?)null);

        var controller = CreateController();
        var result = await controller.Update(99, request, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_RecipeExists_ReturnsNoContent()
    {
        _recipeService.Setup(s => s.DeleteAsync(4, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var controller = CreateController();
        var result = await controller.Delete(4, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_RecipeNotFound_ReturnsNotFound()
    {
        _recipeService.Setup(s => s.DeleteAsync(99, It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var controller = CreateController();
        var result = await controller.Delete(99, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_NonExistentRecipe_ReturnsNotFound()
    {
        var options = new DbContextOptionsBuilder<RecipesDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        using var context = new RecipesDbContext(options);
        var realService = new RecipeService(context, Mock.Of<ILogger<RecipeService>>());
        var controller = new RecipesController(realService, Mock.Of<ILogger<RecipesController>>());

        var result = await controller.Delete(999, CancellationToken.None);

        Assert.IsType<NotFoundResult>(result);
    }
}
