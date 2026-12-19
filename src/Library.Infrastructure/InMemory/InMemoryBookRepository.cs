using Library.Application.Abstractions;
using Library.Domain.Entities;

namespace Library.Infrastructure.InMemory;

/// <summary>წიგნების საცავი მეხსიერებაში (იხ. InMemoryAuthorRepository-ის კომენტარი).</summary>
public sealed class InMemoryBookRepository : IBookRepository
{
    private readonly List<Book> _items;
    private readonly object _gate = new();
    private int _nextId;

    public InMemoryBookRepository(IEnumerable<Book> seed)
    {
        _items = seed.Select(Copy).ToList();
        _nextId = _items.Count == 0 ? 1 : _items.Max(b => b.Id) + 1;
    }

    public Task<IReadOnlyList<Book>> GetAllAsync(CancellationToken ct = default)
    {
        lock (_gate)
        {
            IReadOnlyList<Book> result = _items.OrderBy(b => b.Id).Select(Copy).ToList();
            return Task.FromResult(result);
        }
    }

    public Task<IReadOnlyList<Book>> GetByAuthorAsync(int authorId, CancellationToken ct = default)
    {
        lock (_gate)
        {
            IReadOnlyList<Book> result = _items
                .Where(b => b.AuthorId == authorId)
                .OrderBy(b => b.Year)
                .Select(Copy)
                .ToList();
            return Task.FromResult(result);
        }
    }

    public Task<Book?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        lock (_gate)
        {
            var found = _items.FirstOrDefault(b => b.Id == id);
            return Task.FromResult<Book?>(found is null ? null : Copy(found));
        }
    }

    public Task<bool> IsbnExistsAsync(string isbn, int? excludeBookId = null, CancellationToken ct = default)
    {
        lock (_gate)
        {
            var exists = _items.Any(b => b.Isbn == isbn && b.Id != excludeBookId);
            return Task.FromResult(exists);
        }
    }

    public Task<int> CountByAuthorAsync(int authorId, CancellationToken ct = default)
    {
        lock (_gate)
        {
            return Task.FromResult(_items.Count(b => b.AuthorId == authorId));
        }
    }

    public Task<Book> AddAsync(Book book, CancellationToken ct = default)
    {
        lock (_gate)
        {
            var stored = Copy(book);
            stored.Id = _nextId++;
            _items.Add(stored);
            return Task.FromResult(Copy(stored));
        }
    }

    public Task<bool> UpdateAsync(Book book, CancellationToken ct = default)
    {
        lock (_gate)
        {
            var index = _items.FindIndex(b => b.Id == book.Id);
            if (index < 0)
                return Task.FromResult(false);

            _items[index] = Copy(book);
            return Task.FromResult(true);
        }
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        lock (_gate)
        {
            var removed = _items.RemoveAll(b => b.Id == id) > 0;
            return Task.FromResult(removed);
        }
    }

    private static Book Copy(Book b) => new()
    {
        Id = b.Id,
        Title = b.Title,
        Isbn = b.Isbn,
        Year = b.Year,
        Genre = b.Genre,
        AuthorId = b.AuthorId
    };
}
