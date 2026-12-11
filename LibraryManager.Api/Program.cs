using FluentValidation;
using LibraryManager.Api.DataAccess;
using LibraryManager.Api.DTO.Categories;
using LibraryManager.Api.Endpoints;
using LibraryManager.Api.Mapping;
using LibraryManager.Api.Middleware;
using LibraryManager.Api.Validators;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using System.Diagnostics;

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

builder.Services.AddProblemDetails();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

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
// Example - Inline Version
// ------------------------------------------------------------------------------------------------

// app.Use(async (context, next) =>
// {
//    var stopwatch = Stopwatch.StartNew();

//    context.Response.OnStarting(() =>
//    {
//        stopwatch.Stop();

//        context.Response.Headers["X-Response-Time"] = stopwatch.ElapsedMilliseconds.ToString();

//        return Task.CompletedTask;
//    });

// if(!context.Request.Headers.ContainsKey("X-Api-Key"))
// {
//    context.Response.StatusCode = 401;

//    await context.Response.WriteAsync("Missing API key!");

//    return;
// }

// await next(context);

// });

// ------------------------------------------------------------------------------------------------
// Example - External Version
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