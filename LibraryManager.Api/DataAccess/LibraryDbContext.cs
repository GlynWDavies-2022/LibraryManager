using LibraryManager.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace LibraryManager.Api.DataAccess;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    { }

    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books { get; set; }
    public DbSet<Category> Categories => Set<Category>();
}
