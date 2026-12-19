using Library.Application.Dtos;

namespace Library.Application.Services;

/// <summary>
/// ავტორებთან დაკავშირებული ბიზნეს-ოპერაციები.
/// შეცდომისას ისვრის NotFoundException / ConflictException / BusinessRuleException.
/// </summary>
public interface IAuthorService
{
    Task<IReadOnlyList<AuthorDto>> GetAllAsync(CancellationToken ct = default);
    Task<AuthorDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<AuthorDto> CreateAsync(CreateAuthorRequest request, CancellationToken ct = default);
    Task UpdateAsync(int id, UpdateAuthorRequest request, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
