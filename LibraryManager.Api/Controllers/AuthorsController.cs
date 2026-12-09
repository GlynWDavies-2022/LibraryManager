using LibraryManager.Api.DataAccess;
using LibraryManager.Api.DTO.Authors;
using LibraryManager.Api.Entities;
using LibraryManager.Api.Mapping;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManager.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthorsController(LibraryDbContext dbContext, AuthorMapper authorMapper) : ControllerBase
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

        var author = authorMapper.ToAuthor(createAuthorDto);

        await dbContext.Authors.AddAsync(author);
        await dbContext.SaveChangesAsync();

        var readAuthorDto = authorMapper.ToReadAuthorDto(author);

        return CreatedAtAction(nameof(GetById), new { id = author.Id }, readAuthorDto);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ReadAuthorDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ReadAuthorDto>>> GetAll()
    {
        var authors = await dbContext.Authors.ToListAsync();

        var readAuthorsDto = authors.Select(author => authorMapper.ToReadAuthorDto(author)).ToList();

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

        var readAuthorDto = authorMapper.ToReadAuthorDto(author);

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

        // [N]: The existing author instance from the database is being updated in-place
        //      without creating another object so that the EFCore tracking is unaffected

        authorMapper.UpdateEntity(updateAuthorDto, existingAuthor);

        await dbContext.SaveChangesAsync();

        var readAuthorDto = authorMapper.ToReadAuthorDto(existingAuthor);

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
