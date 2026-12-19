using Library.Application.Dtos;
using Library.Domain.Entities;

namespace Library.Application.Common;

/// <summary>Entity → DTO გარდაქმნა ერთ ადგილზე.</summary>
internal static class Mappings
{
    public static AuthorDto ToDto(this Author author, int bookCount) =>
        new(author.Id, author.FullName, author.BirthYear, author.Country, bookCount);

    public static BookDto ToDto(this Book book, string authorName) =>
        new(book.Id, book.Title, book.Isbn, book.Year, book.Genre, book.AuthorId, authorName);
}
