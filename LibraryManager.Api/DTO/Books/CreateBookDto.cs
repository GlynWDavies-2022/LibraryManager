using System.ComponentModel.DataAnnotations;

namespace LibraryManager.Api.DTO.Books;

public class CreateBookDto
{
    [Required]
    [MaxLength(200)]
    public required string Title { get; init; }
    [Required]
    [Range(0,int.MaxValue)]
    public required int TotalCopies { get; init; }
}
