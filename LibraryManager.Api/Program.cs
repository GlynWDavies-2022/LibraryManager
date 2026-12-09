using FluentValidation;
using LibraryManager.Api.DataAccess;
using LibraryManager.Api.DTO.Categories;
using LibraryManager.Api.Endpoints;
using LibraryManager.Api.Mapping;
using LibraryManager.Api.Validators;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

// ------------------------------------------------------------------------------------------------
// Application Entry Point
// ------------------------------------------------------------------------------------------------

var builder = WebApplication.CreateBuilder(args);

// ------------------------------------------------------------------------------------------------
// Services Container
// ------------------------------------------------------------------------------------------------

builder.Services.AddOpenApi();

builder.Services.AddControllers();

builder.Services.AddRouting(options => options.LowercaseUrls = true);

builder.Services.AddDbContext<LibraryDbContext>(
    options => options.UseNpgsql(
        builder.Configuration.GetConnectionString("LibraryDb")));

builder.Services.AddScoped<AuthorMapper>();
builder.Services.AddScoped<CategoryMapper>();
builder.Services.AddScoped<IValidator<CreateCategoryDto>,CreateCategoryDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateCategoryDto>,UpdateCategoryDtoValidator>();

var app = builder.Build();

// ------------------------------------------------------------------------------------------------
// Http Request Pipeline
// ------------------------------------------------------------------------------------------------

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference();

    await DataSeeder.SeedAsync(app.Services);
}

app.UseHttpsRedirection();

app.MapControllers();

app.MapCategoryEndpoints();

app.Run();

// ------------------------------------------------------------------------------------------------