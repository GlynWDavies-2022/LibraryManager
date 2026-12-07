using LibraryManager.Api.Entities;

namespace LibraryManager.Api.Endpoints;

// No need to create instances of this class

// Its just a container for methods

// Dependencies are injected directly into methods

// Prevents adding state by accident

// It will never be a dependency for any other class:

//    Doesn't need an interface

//    It will never need to be mocked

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

        group.MapGet("/", GetAll);
    }
    
    private static async Task<IResult> GetAll()
    {
        var categories = _categories;

        return Results.Ok(categories);
    }
}
