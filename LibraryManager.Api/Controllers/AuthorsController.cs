using LibraryManager.Api.DataAccess;
using LibraryManager.Api.DTO.Authors;
using LibraryManager.Api.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManager.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthorsController(LibraryDbContext dbContext) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ReadAuthorDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReadAuthorDto>> Create(CreateAuthorDto createAuthorDto)
    {
        if (string.IsNullOrWhiteSpace(createAuthorDto.FirstName))
        {
            return Problem
            (
                detail: "An Author cannot have a blank first name.",
                statusCode: StatusCodes.Status400BadRequest
            );
        }

        if (string.IsNullOrWhiteSpace(createAuthorDto.LastName))
        {
            return Problem
            (
                detail: "An Author cannot have a blank last name.",
                statusCode: StatusCodes.Status400BadRequest
            );
        }

        var author = new Author
        {
            FirstName = createAuthorDto.FirstName,
            LastName = createAuthorDto.LastName,
            YearOfBirth = createAuthorDto.YearOfBirth
        };

        await dbContext.Authors.AddAsync(author);
        await dbContext.SaveChangesAsync();

        var readAuthorDto = new ReadAuthorDto
        {
            Id = author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName,
            YearOfBirth = author.YearOfBirth
        };

        return CreatedAtAction(nameof(GetById), new { id = author.Id }, readAuthorDto);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ReadAuthorDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ReadAuthorDto>>> GetAll()
    {
        var authors = await dbContext.Authors.ToListAsync();

        var readAuthorsDto = authors.Select(author => new ReadAuthorDto
        {
            Id = author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName,
            YearOfBirth = author.YearOfBirth
        }).ToList();

        return Ok(readAuthorsDto);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ReadAuthorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReadAuthorDto>> GetById(int id)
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

        var readAuthorDto = new ReadAuthorDto
        {
            Id = author.Id,
            FirstName = author.FirstName,
            LastName = author.LastName,
            YearOfBirth = author.YearOfBirth
        };

        return Ok(readAuthorDto);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ReadAuthorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReadAuthorDto>> Update(int id, UpdateAuthorDto updateAuthorDto)
    {
        if (string.IsNullOrWhiteSpace(updateAuthorDto.FirstName))
        {
            return Problem
            (
                detail: "An Author cannot have a blank first name.",
                statusCode: StatusCodes.Status400BadRequest
            );
        }

        if (string.IsNullOrWhiteSpace(updateAuthorDto.LastName))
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

        existingAuthor.FirstName = updateAuthorDto.FirstName;
        existingAuthor.LastName = updateAuthorDto.LastName;
        existingAuthor.YearOfBirth = updateAuthorDto.YearOfBirth;

        await dbContext.SaveChangesAsync();

        var readAuthorDto = new ReadAuthorDto
        {
            Id = existingAuthor.Id,
            FirstName = existingAuthor.FirstName,
            LastName = existingAuthor.LastName,
            YearOfBirth = existingAuthor.YearOfBirth
        };

        return Ok(readAuthorDto);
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
