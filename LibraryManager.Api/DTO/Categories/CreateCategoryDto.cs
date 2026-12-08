namespace LibraryManager.Api.DTO.Categories;

public record CreateCategoryDto
{
    public required string Name { get; init; }
}
