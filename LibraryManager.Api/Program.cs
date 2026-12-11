using FluentValidation;
using LibraryManager.Api.DataAccess;
using LibraryManager.Api.DTO.Categories;
using LibraryManager.Api.Endpoints;
using LibraryManager.Api.Filters;
using LibraryManager.Api.Mapping;
using LibraryManager.Api.Middleware;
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
builder.Services.AddScoped<BookMapper>();
builder.Services.AddScoped<CategoryMapper>();
builder.Services.AddScoped<IValidator<CreateCategoryDto>, CreateCategoryDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateCategoryDto>, UpdateCategoryDtoValidator>();

builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddScoped<LogActionFilter>();

// Everything before this line is service registration

var app = builder.Build();

// ------------------------------------------------------------------------------------------------
// Http Request Pipeline
// ------------------------------------------------------------------------------------------------

// Order is important!

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference();

    await DataSeeder.SeedAsync(app.Services);
}

app.UseHttpsRedirection();

// ------------------------------------------------------------------------------------------------
// Custom Middleware
// ------------------------------------------------------------------------------------------------

app.UseMiddleware<RequestTimingMiddleware>();

// Endpoint registration runs at the end of the pipeline after all middleware has run

app.MapControllers();

app.MapCategoryEndpoints();

app.Run();

// ------------------------------------------------------------------------------------------------
// Notes
// ------------------------------------------------------------------------------------------------

// Order:
//     1. Service registration
//     2. App building
//     3. Middleware registration
//     4. Endpoint registration

// ------------------------------------------------------------------------------------------------