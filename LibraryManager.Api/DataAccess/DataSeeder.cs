using LibraryManager.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManager.Api.DataAccess;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();

        // Authors

        if(!await dbContext.Authors.AnyAsync())
        {
            var authors = new List<Author>
            {
                new() { FirstName = "George", LastName = "Orwell", YearOfBirth = 1903 },
                new() { FirstName = "Jane", LastName = "Austen", YearOfBirth = 1775 },
                new() { FirstName = "Mark", LastName = "Twain", YearOfBirth = 1835 },
                new() { FirstName = "Agatha", LastName = "Christie", YearOfBirth = 1890 },
                new() { FirstName = "Ernest", LastName = "Hemingway", YearOfBirth = 1899 }
            };

            dbContext.Authors.AddRange(authors);

            await dbContext.SaveChangesAsync();
        }

        // Categories

        if (!await dbContext.Categories.AnyAsync())
        {
            var categories = new List<Category>
                {
                    new() { Name = "Thrillers" },
                    new() { Name = "Autobiographies" },
                    new() { Name = "Sport" }
                };
            dbContext.Categories.AddRange(categories);
            await dbContext.SaveChangesAsync();
        }
    }
}
