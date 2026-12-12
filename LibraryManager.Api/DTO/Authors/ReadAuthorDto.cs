using LibraryManager.Api.DTO.Books;

namespace LibraryManager.Api.DTO.Authors;

public record ReadAuthorDto
{
    public required int Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public int? YearOfBirth { get; init; }

    // --------------------------------------------------------------------------------------------
    // [W]: Don't use <ReadBookDto> here. It has a collection of Authors and will cause a 
    //      circular reference problem
    // --------------------------------------------------------------------------------------------

    public ICollection<AuthorBookDto> Books { get; init; } = []; 
}

