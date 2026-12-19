using Library.Domain.Entities;

namespace Library.Application.Abstractions;

/// <summary>
/// ავტორების საცავი. Application ფენა მხოლოდ ამ ინტერფეისს იცნობს —
/// რეალიზაცია (in-memory, EF Core, ...) Infrastructure ფენაშია.
/// მეთოდები ასინქრონულია, რომ EF Core-ზე გადასვლისას ინტერფეისი არ შეიცვალოს.
/// </summary>
public interface IAuthorRepository
{
    Task<IReadOnlyList<Author>> GetAllAsync(CancellationToken ct = default);
    Task<Author?> GetByIdAsync(int id, CancellationToken ct = default);

    /// <summary>ინახავს ახალ ავტორს და აბრუნებს მას მინიჭებული Id-ით.</summary>
    Task<Author> AddAsync(Author author, CancellationToken ct = default);

    /// <summary>false — თუ ასეთი Id არ არსებობს.</summary>
    Task<bool> UpdateAsync(Author author, CancellationToken ct = default);

    /// <summary>false — თუ ასეთი Id არ არსებობს.</summary>
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
