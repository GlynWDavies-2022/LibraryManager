using FluentValidation;
using LibraryManager.Api.DataAccess;
using LibraryManager.Api.DTO.Categories;
using LibraryManager.Api.Extensions;
using LibraryManager.Api.Mapping;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManager.Api.Endpoints;

public static class CategoriesEndpoints
{
    public static void MapCategoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/api/categories")
            .WithTags("Categories");

        // Endpoint Registration

        group.MapPost("/", Create)
            .AddEndpointFilter(async (context,next) =>
                {
                    var dto = context.Arguments.OfType<CreateCategoryDto>().FirstOrDefault();

                    var validator = context.HttpContext.RequestServices.GetRequiredService<IValidator<CreateCategoryDto>>();

                    var validationResult = await validator.ValidateAsync(dto);

                    if(!validationResult.IsValid)
                    {
                        return Results.ValidationProblem(validationResult.ToDictionary());
                    }

                    return await next(context);
                })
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

    private static async Task<Results<CreatedAtRoute<ReadCategoryDto>, ProblemHttpResult>> Create(CreateCategoryDto createCategoryDto,
                                                                                                  LibraryDbContext dbContext,
                                                                                                  CategoryMapper categoryMapper)
                                                                                                  // IValidator<CreateCategoryDto> validator)
    {

        // var validationResult = await validator.ValidateAsync(createCategoryDto);

        // if (!validationResult.IsValid)
        // {
        //    return validationResult.ToProblem();
        // }

        if (await dbContext.Categories.AnyAsync(existingCategory => existingCategory.Name == createCategoryDto.Name))
        {
            return TypedResults.Problem(
                detail: $"A category with Name {createCategoryDto.Name} already exists.",
                statusCode: StatusCodes.Status409Conflict);
        }

        var category = categoryMapper.ToCategory(createCategoryDto);

        await dbContext.Categories.AddAsync(category);

        await dbContext.SaveChangesAsync();

        var readCategoryDto = categoryMapper.ToReadCategoryDto(category);

        return TypedResults.CreatedAtRoute(
            readCategoryDto,
            "GetCategoryById",
            new { id = category.Id });
    }

    private static async Task<Ok<List<ReadCategoryDto>>> GetAll(LibraryDbContext dbContext, CategoryMapper categoryMapper)
    {
        var categories = await dbContext.Categories.ToListAsync();

        var readCategoriesDto = categories.Select(category => categoryMapper.ToReadCategoryDto(category)).ToList();

        return TypedResults.Ok(readCategoriesDto);
    }

    private static async Task<Results<Ok<ReadCategoryDto>, ProblemHttpResult>> GetById(int id, LibraryDbContext dbContext, CategoryMapper categoryMapper)
    {
        var category = await dbContext.Categories.FirstOrDefaultAsync(category => category.Id == id);

        if (category is null)
        {
            return TypedResults.Problem(
                detail: $"A category with id {id} was not found in the database.",
                statusCode: StatusCodes.Status404NotFound);
        }

        var readCategoryDto = categoryMapper.ToReadCategoryDto(category);

        return TypedResults.Ok(readCategoryDto);
    }

    private static async Task<Results<Ok<ReadCategoryDto>, ProblemHttpResult>> Update(int id,
                                                                                      UpdateCategoryDto updateCategoryDto,
                                                                                      LibraryDbContext dbContext,
                                                                                      CategoryMapper categoryMapper,
                                                                                      IValidator<UpdateCategoryDto> validator)
    {
        var validationResult = await validator.ValidateAsync(updateCategoryDto);

        if (!validationResult.IsValid)
        {
            return validationResult.ToProblem();
        }

        var existingCategory = await dbContext.Categories.FirstOrDefaultAsync(category => category.Id == id);

        if (existingCategory is null)
        {
            return TypedResults.Problem(
                detail: $"A category with id {id} could not be found.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        if (await dbContext.Categories.AnyAsync(existingCategory => existingCategory.Name == updateCategoryDto.Name))
        {
            return TypedResults.Problem(
                detail: $"A category with Name {updateCategoryDto.Name} already exists.",
                statusCode: StatusCodes.Status409Conflict);
        }

        categoryMapper.UpdateEntity(updateCategoryDto, existingCategory);

        await dbContext.SaveChangesAsync();

        var readCategoryDto = categoryMapper.ToReadCategoryDto(existingCategory);

        return TypedResults.Ok(readCategoryDto);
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

// It seems customary not to do a DTO for the delete operation, since it doesn't return any data.

// ------------------------------------------------------------------------------------------------