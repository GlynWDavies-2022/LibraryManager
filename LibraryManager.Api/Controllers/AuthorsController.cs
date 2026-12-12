using LibraryManager.Api.DataAccess;
using LibraryManager.Api.DTO.Authors;
using LibraryManager.Api.Filters;
using LibraryManager.Api.Mapping;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManager.Api.Controllers;

[ServiceFilter(typeof(LogActionFilter))]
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
        // -----------------------------------------------------------------------------------------------------------------
        // The HttpContext object gives us access to the request and response
        // -----------------------------------------------------------------------------------------------------------------

        var httpContext = HttpContext;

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
        var authors = await dbContext.Authors
            .Include(author => author.Books)
            .ToListAsync();

        var readAuthorsDto = authors.Select(author => authorMapper.ToReadAuthorDto(author)).ToList();

        return Ok(readAuthorsDto);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ReadAuthorDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReadAuthorDto>> GetById(int id)
    {
        var author = await dbContext.Authors
            .Include(author => author.Books)
            .FirstOrDefaultAsync(author => author.Id == id);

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
        var existingAuthor = await dbContext.Authors.FindAsync(id);

        if (existingAuthor is null)
        {
            return Problem
            (
                detail: $"An Author with id {id} could not be found.",
                statusCode: StatusCodes.Status404NotFound
            );
        }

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
