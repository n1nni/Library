using Library.Application.Dtos;

namespace Library.Application.Services;

/// <summary>წიგნებთან დაკავშირებული ბიზნეს-ოპერაციები.</summary>
public interface IBookService
{
    Task<IReadOnlyList<BookDto>> GetAllAsync(CancellationToken ct = default);
    Task<IReadOnlyList<BookDto>> GetByAuthorAsync(int authorId, CancellationToken ct = default);
    Task<BookDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<BookDto> CreateAsync(CreateBookRequest request, CancellationToken ct = default);
    Task UpdateAsync(int id, UpdateBookRequest request, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
