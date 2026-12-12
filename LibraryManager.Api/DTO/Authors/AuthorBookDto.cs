namespace LibraryManager.Api.DTO.Authors;

// ------------------------------------------------------------------------------------------------
// Special DTO to cover the many-to-many relationship between Author and Book and to prevent
// the Stack Overflow error coming from circular references
// This is the properties of a Book without its Authors
// ------------------------------------------------------------------------------------------------

public class AuthorBookDto
{
    public required int Id { get; init; }
    public required string Title { get; set; }
}
