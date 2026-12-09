using System.ComponentModel.DataAnnotations;

namespace LibraryManager.Api.DTO.Authors;

public record UpdateAuthorDto
{
    [Required]
    [MaxLength(50)]
    public required string FirstName { get; init; }

    [Required]
    [MaxLength(50)]
    public required string LastName { get; init; }

    [Range(1900,2026)]
    public int? YearOfBirth { get; init; }
}
