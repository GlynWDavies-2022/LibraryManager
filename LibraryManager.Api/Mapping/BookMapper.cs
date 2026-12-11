using LibraryManager.Api.DTO.Books;
using LibraryManager.Api.Entities;
using Riok.Mapperly.Abstractions;

namespace LibraryManager.Api.Mapping;

[Mapper]
public partial class BookMapper
{
    [MapperIgnoreTarget(nameof(Book.Id))]
    [MapperIgnoreTarget(nameof(Book.AvailableCopies))]
    [MapperIgnoreTarget(nameof(Book.Category))]
    [MapperIgnoreTarget(nameof(Book.Authors))]
    public partial Book ToBook(CreateBookDto source);

    [MapperIgnoreSource(nameof(Book.CategoryId))]
    [MapperIgnoreSource(nameof(Book.Category))]
    [MapperIgnoreSource(nameof(Book.Authors))]
    public partial ReadBookDto ToReadBookDto(Book source);

    [MapperIgnoreTarget(nameof(Book.Id))]
    [MapperIgnoreTarget(nameof(Book.AvailableCopies))]
    [MapperIgnoreTarget(nameof(Book.CategoryId))]
    [MapperIgnoreTarget(nameof(Book.Category))]
    [MapperIgnoreTarget(nameof(Book.Authors))]
    public partial void UpdateEntity(UpdateBookDto source, Book target);
}
