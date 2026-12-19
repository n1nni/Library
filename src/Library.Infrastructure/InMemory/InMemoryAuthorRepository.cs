using Library.Application.Abstractions;
using Library.Domain.Entities;

namespace Library.Infrastructure.InMemory;

/// <summary>
/// ავტორების საცავი მეხსიერებაში. რეგისტრირებულია როგორც Singleton,
/// ამიტომ რამდენიმე მოთხოვნა პარალელურად მიმართავს — წვდომა lock-ით არის დაცული.
/// გარეთ ყოველთვის ასლი გადის: ასე ქცევა ბაზას ჰგავს — ობიექტის შეცვლა
/// UpdateAsync-ის გამოძახების გარეშე შენახულ მონაცემზე გავლენას არ ახდენს.
/// </summary>
public sealed class InMemoryAuthorRepository : IAuthorRepository
{
    private readonly List<Author> _items;
    private readonly object _gate = new();
    private int _nextId;

    public InMemoryAuthorRepository(IEnumerable<Author> seed)
    {
        _items = seed.Select(Copy).ToList();
        _nextId = _items.Count == 0 ? 1 : _items.Max(a => a.Id) + 1;
    }

    public Task<IReadOnlyList<Author>> GetAllAsync(CancellationToken ct = default)
    {
        lock (_gate)
        {
            IReadOnlyList<Author> result = _items.OrderBy(a => a.Id).Select(Copy).ToList();
            return Task.FromResult(result);
        }
    }

    public Task<Author?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        lock (_gate)
        {
            var found = _items.FirstOrDefault(a => a.Id == id);
            return Task.FromResult<Author?>(found is null ? null : Copy(found));
        }
    }

    public Task<Author> AddAsync(Author author, CancellationToken ct = default)
    {
        lock (_gate)
        {
            var stored = Copy(author);
            stored.Id = _nextId++;
            _items.Add(stored);
            return Task.FromResult(Copy(stored));
        }
    }

    public Task<bool> UpdateAsync(Author author, CancellationToken ct = default)
    {
        lock (_gate)
        {
            var index = _items.FindIndex(a => a.Id == author.Id);
            if (index < 0)
                return Task.FromResult(false);

            _items[index] = Copy(author);
            return Task.FromResult(true);
        }
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        lock (_gate)
        {
            var removed = _items.RemoveAll(a => a.Id == id) > 0;
            return Task.FromResult(removed);
        }
    }

    private static Author Copy(Author a) => new()
    {
        Id = a.Id,
        FullName = a.FullName,
        BirthYear = a.BirthYear,
        Country = a.Country
    };
}
