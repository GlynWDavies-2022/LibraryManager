namespace LibraryManager.Api.Entities;

// ------------------------------------------------------------------------------------------------
// Relationships
//
// Category : Book
//    1     :  M
//
// ------------------------------------------------------------------------------------------------

public class Category
{
    public int Id { get; set; }
    public required string Name { get; set; }
}
