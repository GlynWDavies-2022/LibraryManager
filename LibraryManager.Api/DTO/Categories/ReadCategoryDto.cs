namespace LibraryManager.Api.DTO.Categories;

public record ReadCategoryDto
{
    public required int Id { get; init; }
    public required string Name { get; init; }
}

