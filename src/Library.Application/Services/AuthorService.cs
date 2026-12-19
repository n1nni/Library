using Library.Application.Abstractions;
using Library.Application.Common;
using Library.Application.Dtos;
using Library.Application.Exceptions;
using Library.Domain.Entities;

namespace Library.Application.Services;

/// <summary>
/// ბიზნეს-წესები ავტორებისთვის:
///  1. დაბადების წელი მომავალში ვერ იქნება;
///  2. დაბადების წელი ვერ იქნება ავტორის რომელიმე წიგნის წელზე გვიან;
///  3. ავტორს, რომელსაც წიგნები აქვს, ვერ წავშლით (409).
/// </summary>
public sealed class AuthorService(
    IAuthorRepository authors,
    IBookRepository books,
    TimeProvider clock) : IAuthorService
{
    public async Task<IReadOnlyList<AuthorDto>> GetAllAsync(CancellationToken ct = default)
    {
        var all = await authors.GetAllAsync(ct);

        var result = new List<AuthorDto>(all.Count);
        foreach (var author in all)
        {
            var bookCount = await books.CountByAuthorAsync(author.Id, ct);
            result.Add(author.ToDto(bookCount));
        }
        return result;
    }

    public async Task<AuthorDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var author = await GetExistingAsync(id, ct);
        var bookCount = await books.CountByAuthorAsync(id, ct);
        return author.ToDto(bookCount);
    }

    public async Task<AuthorDto> CreateAsync(CreateAuthorRequest request, CancellationToken ct = default)
    {
        EnsureBirthYearNotInFuture(request.BirthYear);

        var author = new Author
        {
            FullName = request.FullName.Trim(),
            BirthYear = request.BirthYear,
            Country = string.IsNullOrWhiteSpace(request.Country) ? null : request.Country.Trim()
        };

        var created = await authors.AddAsync(author, ct);
        return created.ToDto(bookCount: 0);
    }

    public async Task UpdateAsync(int id, UpdateAuthorRequest request, CancellationToken ct = default)
    {
        var author = await GetExistingAsync(id, ct);

        EnsureBirthYearNotInFuture(request.BirthYear);

        if (request.BirthYear is int birthYear)
        {
            var authored = await books.GetByAuthorAsync(id, ct);
            var earliest = authored.OrderBy(b => b.Year).FirstOrDefault();
            if (earliest is not null && earliest.Year < birthYear)
                throw new BusinessRuleException(
                    $"დაბადების წელი ({birthYear}) ვერ იქნება წიგნის „{earliest.Title}“ წელზე ({earliest.Year}) გვიან.");
        }

        author.FullName = request.FullName.Trim();
        author.BirthYear = request.BirthYear;
        author.Country = string.IsNullOrWhiteSpace(request.Country) ? null : request.Country.Trim();

        await authors.UpdateAsync(author, ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        await GetExistingAsync(id, ct);

        var bookCount = await books.CountByAuthorAsync(id, ct);
        if (bookCount > 0)
            throw new ConflictException($"ავტორს აქვს {bookCount} წიგნი. ჯერ წიგნები წაშალეთ ან სხვა ავტორს მიაკუთვნეთ.");

        await authors.DeleteAsync(id, ct);
    }

    // ---- დამხმარე მეთოდები ----

    private async Task<Author> GetExistingAsync(int id, CancellationToken ct) =>
        await authors.GetByIdAsync(id, ct) ?? throw new NotFoundException("ავტორი", id);

    private void EnsureBirthYearNotInFuture(int? birthYear)
    {
        var currentYear = clock.GetUtcNow().Year;
        if (birthYear is int year && year > currentYear)
            throw new BusinessRuleException($"დაბადების წელი ({year}) მომავალში ვერ იქნება.");
    }
}
