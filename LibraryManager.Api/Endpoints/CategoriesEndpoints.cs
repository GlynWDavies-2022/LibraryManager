using LibraryManager.Api.Entities;
using Microsoft.AspNetCore.Http.HttpResults;

namespace LibraryManager.Api.Endpoints;

public static class CategoriesEndpoints
{
    // Fake Data

    private static List<Category> _categories = 
        [
            new Category { Id = 1, Name = "Thrillers"},
            new Category { Id = 2, Name = "Autobiographies"},
            new Category { Id = 3, Name = "Sport"}
        ];

    public static void MapCategoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/api/categories")
            .WithTags("Categories");

        // Endpoint Registration

        group.MapPost("/", Create);

        group.MapGet("/", GetAll);

        group.MapGet("/{id:int}", GetById)
            .WithName("GetCategoryById");
    }

    private static async Task<Results<CreatedAtRoute<Category>,Conflict,BadRequest>> Create(Category category)
    {
        if(string.IsNullOrWhiteSpace(category.Name))
        {
            return TypedResults.BadRequest();
        }

        if(_categories.Any(existingCategory => existingCategory.Id == category.Id))
        {
            return TypedResults.Conflict();
        }

        if (_categories.Any(existingCategory => existingCategory.Name == category.Name))
        {
            return TypedResults.Conflict();
        }

        _categories.Add(category);

        return TypedResults.CreatedAtRoute(
            category,
            "GetCategoryById",
            new { id = category.Id });
    }

    private static async Task<Ok<List<Category>>> GetAll()
    {
        var categories = _categories;

        return TypedResults.Ok(categories);
    }

    private static async Task<Results<Ok<Category>,NotFound>> GetById(int id)
    {
        var category = _categories.FirstOrDefault(category => category.Id == id);

        if (category is null)
        {
            return TypedResults.NotFound();
        }

        return TypedResults.Ok(category);
    }
}

// ------------------------------------------------------------------------------------------------
// Notes
// ------------------------------------------------------------------------------------------------

// No need to create instances of this class

// Its just a container for methods

// Dependencies are injected directly into methods

// Prevents adding state by accident

// It will never be a dependency for any other class:

//    Doesn't need an interface

//    It will never need to be mocked

// Produces is specific to minimal API's. Controllers use attributes instead.

// ------------------------------------------------------------------------------------------------