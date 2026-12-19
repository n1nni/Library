using Library.Domain.Entities;

namespace Library.Application.Abstractions;

/// <summary>წიგნების საცავი.</summary>
public interface IBookRepository
{
    Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<Book>> GetByAuthorAsync(int authorId, CancellationToken ct = default);
    Task<Book?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>არსებობს თუ არა წიგნი ამ ISBN-ით (excludeBookId — განახლებისას საკუთარი თავის გამოსარიცხად).</summary>
    Task<bool> IsbnExistsAsync(string isbn, int? excludeBookId = null, CancellationToken ct = default);

    Task<int> CountByAuthorAsync(int authorId, CancellationToken ct = default);

    Task<Book> AddAsync(Book book, CancellationToken ct = default);
    Task<bool> UpdateAsync(Book book, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
