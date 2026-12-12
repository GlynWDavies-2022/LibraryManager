using LibraryManager.Api.DataAccess;
using LibraryManager.Api.DTO.Books;
using LibraryManager.Api.Mapping;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManager.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BooksController(LibraryDbContext dbContext, BookMapper bookMapper) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ReadBookDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReadBookDto>> Create(CreateBookDto createBookDto)
    {
        var category = await dbContext.Categories.FirstOrDefaultAsync(category => category.Id == createBookDto.CategoryId);

        if(category is null)
        {
            return Problem(
                detail: $"Category with Id {createBookDto.CategoryId} does not exist.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var authors = await dbContext.Authors
            .Where(author => createBookDto.AuthorIds.Contains(author.Id))
            .ToListAsync();

        if(authors.Count != createBookDto.AuthorIds.Count)
        {
            return Problem(
                detail: "One or more of the provided author ids is not valid.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var httpContext = HttpContext;

        var book = bookMapper.ToBook(createBookDto);

        book.AvailableCopies = book.TotalCopies;

        book.Category = category;

        book.Authors = authors;

        await dbContext.Books.AddAsync(book);

        await dbContext.SaveChangesAsync();

        var readBookDto = bookMapper.ToReadBookDto(book);

        return CreatedAtAction(nameof(GetById), new { id = book.Id }, readBookDto);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ReadBookDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ReadBookDto>>> GetAll()
    {
        var books = await dbContext.Books
            .Include(book => book.Category)
            .Include(book => book.Authors)
            .ToListAsync();

        var readBooksDto = books.Select(book => bookMapper.ToReadBookDto(book)).ToList();

        return Ok(readBooksDto);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ReadBookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReadBookDto>> GetById(int id)
    {
        var book = await dbContext.Books
            .Include(book => book.Category)
            .Include(book => book.Authors)
            .FirstOrDefaultAsync(book => book.Id == id);

        if (book is null)
        {
            return Problem
            (
                detail: $"An Book with id {id} could not be found.",
                statusCode: StatusCodes.Status404NotFound
            );
        }

        var readBookDto = bookMapper.ToReadBookDto(book);

        return Ok(readBookDto);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ReadBookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReadBookDto>> Update(int id, UpdateBookDto updateBookDto)
    {

        var category = await dbContext.Categories.FirstOrDefaultAsync(category => category.Id == updateBookDto.CategoryId);

        if (category is null)
        {
            return Problem(
                detail: $"Category with Id {updateBookDto.CategoryId} does not exist.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var authors = await dbContext.Authors
            .Where(author => updateBookDto.AuthorIds.Contains(author.Id))
            .ToListAsync();

        if (authors.Count != updateBookDto.AuthorIds.Count)
        {
            return Problem(
                detail: "One or more of the provided author ids is not valid.",
                statusCode: StatusCodes.Status400BadRequest);
        }

        var existingBook = await dbContext.Books
            .Include(book => book.Authors)
            .FirstOrDefaultAsync(book => book.Id == id);

        if (existingBook is null)
        {
            return Problem
            (
                detail: $"An Book with id {id} could not be found.",
                statusCode: StatusCodes.Status404NotFound
            );
        }

        bookMapper.UpdateEntity(updateBookDto, existingBook);

        existingBook.Category = category;

        existingBook.Authors = authors;

        await dbContext.SaveChangesAsync();

        var readBookDto = bookMapper.ToReadBookDto(existingBook);

        return Ok(readBookDto);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await dbContext.Books.FindAsync(id);

        if (book is null)
        {
            return Problem
            (
                detail: $"An Book with id {id} could not be found.",
                statusCode: StatusCodes.Status404NotFound
            );
        }

        dbContext.Books.Remove(book);
        await dbContext.SaveChangesAsync();

        return NoContent();
    }
}
