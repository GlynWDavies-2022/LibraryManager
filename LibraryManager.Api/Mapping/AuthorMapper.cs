using LibraryManager.Api.DTO.Authors;
using LibraryManager.Api.Entities;
using Riok.Mapperly.Abstractions;

namespace LibraryManager.Api.Mapping;

[Mapper]
public partial class AuthorMapper
{
    [MapperIgnoreTarget(nameof(Author.Id))]
    [MapperIgnoreTarget(nameof(Author.Books))]
    public partial Author ToAuthor(CreateAuthorDto source);

    [MapperIgnoreSource(nameof(Author.Books))]
    public partial ReadAuthorDto ToReadAuthorDto(Author source);

    [MapperIgnoreTarget(nameof(Author.Id))]
    [MapperIgnoreTarget(nameof(Author.Books))]
    public partial void UpdateEntity(UpdateAuthorDto source, Author target);
}
