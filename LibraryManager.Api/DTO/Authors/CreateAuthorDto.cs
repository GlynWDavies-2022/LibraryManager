namespace LibraryManager.Api.DTO.Authors;

public record CreateAuthorDto
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public int? YearOfBirth { get; init; }
}
