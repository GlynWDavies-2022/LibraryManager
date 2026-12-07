using LibraryManager.Api.Entities;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManager.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthorsController : ControllerBase
{
    private static List<Author> _authors =
        [
            new Author { Id = 1, FirstName = "Dan", LastName = "Brown", YearOfBirth = 1964 },
            new Author { Id = 2, FirstName = "Joanna", LastName = "Rowling", YearOfBirth = 1965},
            new Author { Id = 3, FirstName = "John", LastName = "Grisham", YearOfBirth = 1955}
        ];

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

        if (_authors.Any(existingAuthor => existingAuthor.Id == author.Id))
        {
            return Problem
            (
                detail: $"An Author with id {author.Id} already exists.",
                statusCode: StatusCodes.Status409Conflict
            );
        }

        _authors.Add(author);

        return CreatedAtAction(nameof(GetById), new { id = author.Id }, author);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<Author>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<Author>>> GetAll()
    {
        return Ok(_authors);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(Author), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<Author>> GetById(int id)
    {
        var author = _authors.FirstOrDefault(author => author.Id == id);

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

        var existingAuthor = _authors.FirstOrDefault(author => author.Id == id);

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

        return Ok(existingAuthor);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var author = _authors.FirstOrDefault(author => author.Id == id);

        if (author is null)
        {
            return Problem
            (
                detail: $"An Author with id {id} could not be found.",
                statusCode: StatusCodes.Status404NotFound
            );
        }

        _authors.Remove(author);

        return NoContent();
    }
}
