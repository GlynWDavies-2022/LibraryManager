using LibraryManager.Api.DTO.Authors;

namespace LibraryManager.Api.DTO.Books;

public class ReadBookDto
{
    public required int Id { get; init; }
    public required string Title { get; init; }
    public required int AvailableCopies { get; init; }
    public required int TotalCopies { get; init; }
    public string? CategoryName { get; init; }

    // --------------------------------------------------------------------------------------------
    // [W]: Don't use <ReadAuthorDto> here. It has a collection of Books and will cause a 
    //      circular reference problem
    // --------------------------------------------------------------------------------------------
    
    public ICollection<BookAuthorDto> Authors { get; init; } = [];
}
