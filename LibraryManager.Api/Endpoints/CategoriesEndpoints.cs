using LibraryManager.Api.DataAccess;
using LibraryManager.Api.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace LibraryManager.Api.Endpoints;

public static class CategoriesEndpoints
{
    // Fake Data

    // private static List<Category> _categories = 
    //    [
    //        new Category { Id = 1, Name = "Thrillers"},
    //        new Category { Id = 2, Name = "Autobiographies"},
    //        new Category { Id = 3, Name = "Sport"}
    //    ];

    public static void MapCategoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/api/categories")
            .WithTags("Categories");

        // Endpoint Registration

        group.MapPost("/", Create)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapGet("/", GetAll);

        group.MapGet("/{id:int}", GetById)
            .WithName("GetCategoryById")
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPut("/{id:int}", Update)
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapDelete("/{id}", Delete)
            .ProducesProblem(StatusCodes.Status400BadRequest);
    }

    private static async Task<Results<CreatedAtRoute<Category>, ProblemHttpResult>> Create(Category category, LibraryDbContext dbContext)
    {
        if (string.IsNullOrWhiteSpace(category.Name))
        {
            return TypedResults.Problem(
                detail: "The category name cannot be blank",
                statusCode: StatusCodes.Status400BadRequest);
        }

        if (await dbContext.Categories.AnyAsync(existingCategory => existingCategory.Id == category.Id))
        {
            return TypedResults.Problem(
                detail: $"A category with Id {category.Id} already exists.",
                statusCode: StatusCodes.Status409Conflict);
        }

        if (await dbContext.Categories.AnyAsync(existingCategory => existingCategory.Name == category.Name))
        {
            return TypedResults.Problem(
                detail: $"A category with Name {category.Name} already exists.",
                statusCode: StatusCodes.Status409Conflict);
        }

        await dbContext.Categories.AddAsync(category);

        await dbContext.SaveChangesAsync();

        return TypedResults.CreatedAtRoute(
            category,
            "GetCategoryById",
            new { id = category.Id });
    }

    private static async Task<Ok<List<Category>>> GetAll(LibraryDbContext dbContext)
    {
        var categories = await dbContext.Categories.ToListAsync();

        return TypedResults.Ok(categories);
    }

    private static async Task<Results<Ok<Category>, ProblemHttpResult>> GetById(int id, LibraryDbContext dbContext)
    {
        var category = await dbContext.Categories.FirstOrDefaultAsync(category => category.Id == id);

        if (category is null)
        {
            return TypedResults.Problem(
                detail: $"A category with id {id} was not found in the database.",
                statusCode: StatusCodes.Status404NotFound);
        }

        return TypedResults.Ok(category);
    }

    private static async Task<Results<Ok<Category>, ProblemHttpResult>> Update(int id, Category updatedCategory, LibraryDbContext dbContext)
    {
        if (string.IsNullOrWhiteSpace(updatedCategory.Name))
        {
            return TypedResults.Problem(
                detail: "The category name cannot be blank",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var existingCategory = await dbContext.Categories.FirstOrDefaultAsync(category => category.Id == id);

        if (existingCategory is null)
        {
            return TypedResults.Problem(
                detail: $"A category with id {id} could not be found.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        if (await dbContext.Categories.AnyAsync(existingCategory => existingCategory.Name == updatedCategory.Name))
        {
            return TypedResults.Problem(
                detail: $"A category with Name {updatedCategory.Name} already exists.",
                statusCode: StatusCodes.Status409Conflict);
        }

        existingCategory.Name = updatedCategory.Name;

        await dbContext.SaveChangesAsync();

        return TypedResults.Ok(existingCategory);
    }

    private static async Task<Results<NoContent, ProblemHttpResult>> Delete(int id, LibraryDbContext dbContext)
    {
        var categoryToDelete = await dbContext.Categories.FindAsync(id);

        if (categoryToDelete is null)
        {
            return TypedResults.Problem(
                detail: $"A category with id {id} could not be found.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        dbContext.Categories.Remove(categoryToDelete);

        await dbContext.SaveChangesAsync();

        return TypedResults.NoContent();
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

// You can also return a 204 No Content from a PUT method.

// ------------------------------------------------------------------------------------------------