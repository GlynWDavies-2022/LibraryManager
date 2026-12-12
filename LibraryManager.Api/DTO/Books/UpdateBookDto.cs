using System.ComponentModel.DataAnnotations;

namespace LibraryManager.Api.DTO.Books;

public class UpdateBookDto
{
    [Required]
    [MaxLength(200)]
    public required string Title { get; init; }

    [Required]
    [Range(0, int.MaxValue)]
    public required int TotalCopies { get; init; }

    [Required]
    [Range(1, int.MaxValue)]
    public required int CategoryId { get; set; }

    [MinLength(1)]
    public required ICollection<int> AuthorIds { get; set; }
}