using Microsoft.EntityFrameworkCore;
using RecipesApi.Data;
using RecipesApi.Models;
using RecipesApi.Service;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<RecipesDbContext>(options =>
    options.UseInMemoryDatabase("RecipesDb"));

builder.Services.AddScoped<RecipeService>();
builder.Services.AddSingleton<AuthService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

app.Urls.Add("http://localhost:5035");

// Seed sample data if the DB is empty
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<RecipesDbContext>();
    if (!context.Recipes.Any())
    {
        context.Recipes.AddRange(
            new Recipe
            {
                Title = "Spaghetti Carbonara",
                Description = "A classic Italian pasta dish with eggs, cheese, pancetta, and pepper.",
                Ingredients = "400g spaghetti, 200g pancetta, 4 eggs, 100g Pecorino Romano, black pepper",
                Instructions = "Cook pasta. Fry pancetta. Mix eggs and cheese. Combine off heat to avoid scrambling.",
                CreatedAt = DateTime.UtcNow,
            },
            new Recipe
            {
                Title = "Chicken Tikka Masala",
                Description = "Creamy, spiced tomato curry with tender grilled chicken.",
                Ingredients = "600g chicken breast, 400g canned tomatoes, 200ml cream, tikka spice blend, garlic, ginger",
                Instructions = "Marinate chicken. Grill. Make sauce with tomatoes and spices. Combine and simmer.",
                CreatedAt = DateTime.UtcNow,
            },
            new Recipe
            {
                Title = "Avocado Toast",
                Description = "Simple, healthy toast topped with smashed avocado and seasoning.",
                Ingredients = "2 slices sourdough, 1 avocado, lemon juice, chilli flakes, salt, pepper",
                Instructions = "Toast bread. Smash avocado with lemon juice. Spread on toast. Season and serve.",
                CreatedAt = DateTime.UtcNow,
            });
        context.SaveChanges();
    }
}

app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();
