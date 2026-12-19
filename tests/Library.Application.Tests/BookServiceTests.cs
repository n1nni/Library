using Library.Application.Dtos;
using Library.Application.Exceptions;
using Library.Application.Services;
using Library.Domain.Entities;
using Library.Infrastructure.InMemory;

namespace Library.Application.Tests;

/// <summary>
/// სერვისს ვტესტავთ HTTP-ის გარეშე — ეს შესაძლებელია მხოლოდ იმიტომ,
/// რომ ლოგიკა კონტროლერში კი არა, სერვისშია.
/// </summary>
public class BookServiceTests
{
    private static BookService CreateService()
    {
        var authors = new InMemoryAuthorRepository(
        [
            new Author { Id = 1, FullName = "ტესტ ავტორი", BirthYear = 1900 }
        ]);
        var books = new InMemoryBookRepository(
        [
            new Book { Id = 1, Title = "არსებული წიგნი", Isbn = "9780000000011", Year = 1950, AuthorId = 1 }
        ]);
        return new BookService(books, authors, FixedTimeProvider.Year(2026));
    }

    [Fact]
    public async Task CreateAsync_ValidRequest_ReturnsBookWithNewIdAndNormalizedIsbn()
    {
        var service = CreateService();

        var created = await service.CreateAsync(
            new CreateBookRequest("ახალი წიგნი", "978-0-00-000002-8", 2000, "რომანი", AuthorId: 1));

        Assert.Equal(2, created.Id);
        Assert.Equal("9780000000028", created.Isbn);
        Assert.Equal("ტესტ ავტორი", created.AuthorName);
    }

    [Fact]
    public async Task CreateAsync_DuplicateIsbnWithHyphens_ThrowsConflict()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<ConflictException>(() => service.CreateAsync(
            new CreateBookRequest("დუბლიკატი", "978-0-00-000001-1", 2000, null, AuthorId: 1)));
    }

    [Fact]
    public async Task CreateAsync_UnknownAuthor_ThrowsBusinessRule()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<BusinessRuleException>(() => service.CreateAsync(
            new CreateBookRequest("წიგნი", "9780000000035", 2000, null, AuthorId: 42)));
    }

    [Theory]
    [InlineData(2027)]   // მომავალში
    [InlineData(1899)]   // ავტორის დაბადებამდე
    public async Task CreateAsync_InvalidYear_ThrowsBusinessRule(int year)
    {
        var service = CreateService();

        await Assert.ThrowsAsync<BusinessRuleException>(() => service.CreateAsync(
            new CreateBookRequest("წიგნი", "9780000000035", year, null, AuthorId: 1)));
    }

    [Fact]
    public async Task UpdateAsync_SameIsbnOnSameBook_DoesNotThrow()
    {
        var service = CreateService();

        await service.UpdateAsync(1,
            new UpdateBookRequest("ახალი სათაური", "9780000000011", 1950, null, AuthorId: 1));

        var updated = await service.GetByIdAsync(1);
        Assert.Equal("ახალი სათაური", updated.Title);
    }

    [Fact]
    public async Task DeleteAsync_MissingBook_ThrowsNotFound()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<NotFoundException>(() => service.DeleteAsync(999));
    }
}
