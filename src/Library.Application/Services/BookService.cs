using Library.Application.Abstractions;
using Library.Application.Common;
using Library.Application.Dtos;
using Library.Application.Exceptions;
using Library.Domain.Entities;

namespace Library.Application.Services;

/// <summary>
/// ბიზნეს-წესები წიგნებისთვის:
///  1. ავტორი უნდა არსებობდეს (400);
///  2. ISBN ნორმალიზდება და უნიკალურია (409);
///  3. გამოცემის წელი მომავალში ვერ იქნება და ვერ იქნება ავტორის დაბადებამდე (400).
/// </summary>
public sealed class BookService(
    IBookRepository books,
    IAuthorRepository authors,
    TimeProvider clock) : IBookService
{
    private const string UnknownAuthor = "უცნობი ავტორი";

    public async Task<IReadOnlyList<BookDto>> GetAllAsync(CancellationToken ct = default)
    {
        var all = await books.GetAllAsync(ct);
        var authorNames = await GetAuthorNamesAsync(ct);

        return all
            .Select(b => b.ToDto(authorNames.GetValueOrDefault(b.AuthorId, UnknownAuthor)))
            .ToList();
    }

    public async Task<IReadOnlyList<BookDto>> GetByAuthorAsync(int authorId, CancellationToken ct = default)
    {
        var author = await authors.GetByIdAsync(authorId, ct)
                     ?? throw new NotFoundException("ავტორი", authorId);

        var authored = await books.GetByAuthorAsync(authorId, ct);
        return authored.Select(b => b.ToDto(author.FullName)).ToList();
    }

    public async Task<BookDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var book = await GetExistingAsync(id, ct);
        var author = await authors.GetByIdAsync(book.AuthorId, ct);
        return book.ToDto(author?.FullName ?? UnknownAuthor);
    }

    public async Task<BookDto> CreateAsync(CreateBookRequest request, CancellationToken ct = default)
    {
        var author = await GetAuthorForBookAsync(request.AuthorId, ct);
        EnsureYearIsValid(request.Year, author);

        var isbn = IsbnNormalizer.Normalize(request.Isbn);
        if (await books.IsbnExistsAsync(isbn, excludeBookId: null, ct))
            throw new ConflictException($"წიგნი ISBN {isbn}-ით უკვე არსებობს.");

        var book = new Book
        {
            Title = request.Title.Trim(),
            Isbn = isbn,
            Year = request.Year,
            Genre = string.IsNullOrWhiteSpace(request.Genre) ? null : request.Genre.Trim(),
            AuthorId = author.Id
        };

        var created = await books.AddAsync(book, ct);
        return created.ToDto(author.FullName);
    }

    public async Task UpdateAsync(int id, UpdateBookRequest request, CancellationToken ct = default)
    {
        var book = await GetExistingAsync(id, ct);
        var author = await GetAuthorForBookAsync(request.AuthorId, ct);
        EnsureYearIsValid(request.Year, author);

        var isbn = IsbnNormalizer.Normalize(request.Isbn);
        if (await books.IsbnExistsAsync(isbn, excludeBookId: id, ct))
            throw new ConflictException($"სხვა წიგნს უკვე აქვს ISBN {isbn}.");

        book.Title = request.Title.Trim();
        book.Isbn = isbn;
        book.Year = request.Year;
        book.Genre = string.IsNullOrWhiteSpace(request.Genre) ? null : request.Genre.Trim();
        book.AuthorId = author.Id;

        await books.UpdateAsync(book, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var deleted = await books.DeleteAsync(id, ct);
        if (!deleted)
            throw new NotFoundException("წიგნი", id);
    }

    // ---- დამხმარე მეთოდები ----

    private async Task<Book> GetExistingAsync(int id, CancellationToken ct) =>
        await books.GetByIdAsync(id, ct) ?? throw new NotFoundException("წიგნი", id);

    /// <summary>
    /// წიგნის შექმნისას არარსებული ავტორი — მოთხოვნის შეცდომაა (400), და არა 404:
    /// URL-ში მითითებული რესურსი (/api/books) ხომ არსებობს.
    /// </summary>
    private async Task<Author> GetAuthorForBookAsync(int authorId, CancellationToken ct) =>
        await authors.GetByIdAsync(authorId, ct)
        ?? throw new BusinessRuleException($"ავტორი Id = {authorId} არ არსებობს.");

    private void EnsureYearIsValid(int year, Author author)
    {
        var currentYear = clock.GetUtcNow().Year;
        if (year > currentYear)
            throw new BusinessRuleException($"გამოცემის წელი ({year}) მომავალში ვერ იქნება.");

        if (author.BirthYear is int birthYear && year < birthYear)
            throw new BusinessRuleException(
                $"გამოცემის წელი ({year}) ვერ იქნება ავტორის დაბადების წელზე ({birthYear}) ადრე.");
    }

    private async Task<Dictionary<int, string>> GetAuthorNamesAsync(CancellationToken ct)
    {
        var all = await authors.GetAllAsync(ct);
        return all.ToDictionary(a => a.Id, a => a.FullName);
    }
}
