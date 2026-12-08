using LibraryManager.Api.DataAccess;
using LibraryManager.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManager.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthorsController(LibraryDbContext dbContext) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(Author), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<Author>> Create(Author author)
    {
        if(string.IsNullOrWhiteSpace(author.FirstName))
        {
            return Problem
            (
                detail: "An Author cannot have a blank first name.",
                statusCode: StatusCodes.Status400BadRequest
            );
        }

        if (string.IsNullOrWhiteSpace(author.LastName))
        {
            return Problem
            (
                detail: "An Author cannot have a blank last name.",
                statusCode: StatusCodes.Status400BadRequest
            );
        }

        await dbContext.Authors.AddAsync(author);

        await dbContext.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = author.Id }, author);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<Author>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<Author>>> GetAll()
    {
        var authors = await dbContext.Authors.ToListAsync();

        return Ok(authors);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Author), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Author>> GetById(int id)
    {
        var author = await dbContext.Authors.FindAsync(id);

        if (author is null)
        {
            return Problem
            (
                detail: $"An Author with id {id} could not be found.",
                statusCode: StatusCodes.Status404NotFound
            );
        }

        return Ok(author);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(Author), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Author>> Update(int id, Author author)
    {
        if (string.IsNullOrWhiteSpace(author.FirstName))
        {
            return Problem
            (
                detail: "An Author cannot have a blank first name.",
                statusCode: StatusCodes.Status400BadRequest
            );
        }

        if (string.IsNullOrWhiteSpace(author.LastName))
        {
            return Problem
            (
                detail: "An Author cannot have a blank last name.",
                statusCode: StatusCodes.Status400BadRequest
            );
        }

        var existingAuthor = await dbContext.Authors.FindAsync(id);

        if (existingAuthor is null)
        {
            return Problem
            (
                detail: $"An Author with id {id} could not be found.",
                statusCode: StatusCodes.Status404NotFound
            );
        }

        existingAuthor.FirstName = author.FirstName;
        existingAuthor.LastName = author.LastName;
        existingAuthor.YearOfBirth = author.YearOfBirth;

        await dbContext.SaveChangesAsync();

        return Ok(existingAuthor);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var author = await dbContext.Authors.FindAsync(id);

        if (author is null)
        {
            return Problem
            (
                detail: $"An Author with id {id} could not be found.",
                statusCode: StatusCodes.Status404NotFound
            );
        }

        dbContext.Authors.Remove(author);
        await dbContext.SaveChangesAsync();

        return NoContent();
    }
}
