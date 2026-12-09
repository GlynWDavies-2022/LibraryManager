using LibraryManager.Api.DTO.Categories;
using LibraryManager.Api.Entities;
using Riok.Mapperly.Abstractions;

namespace LibraryManager.Api.Mapping;

[Mapper]
public partial class CategoryMapper
{
    [MapperIgnoreTarget(nameof(Category.Id))]
    public partial Category ToCategory(CreateCategoryDto source);
    public partial ReadCategoryDto ToReadCategoryDto(Category source);

    [MapperIgnoreTarget(nameof(Category.Id))]
    public partial void UpdateEntity(UpdateCategoryDto source, Category target);
}
