namespace LibraryManager.Api.DTO.Books;

// ------------------------------------------------------------------------------------------------
// Special DTO to cover the many-to-many relationship between Author and Book and to prevent
// the Stack Overflow error coming from circular references
// This is the properties of an Author without its Books
// ------------------------------------------------------------------------------------------------

public class BookAuthorDto
{
    public required int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }

}
