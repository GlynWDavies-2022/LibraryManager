using LibraryManager.Api.DTO.Authors;
using LibraryManager.Api.Entities;
using Riok.Mapperly.Abstractions;
using System.Security;

namespace LibraryManager.Api.Mapping;

[Mapper]
public partial class AuthorMapper
{
    [MapperIgnoreTarget(nameof(Author.Id))]
    public partial Author ToAuthor(CreateAuthorDto source);
    public partial ReadAuthorDto ToReadAuthorDto(Author source);

    [MapperIgnoreTarget(nameof(Author.Id))]
    public partial void UpdateEntity(UpdateAuthorDto source, Author target);
}
