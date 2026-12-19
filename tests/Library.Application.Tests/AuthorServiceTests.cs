using Library.Application.Dtos;
using Library.Application.Exceptions;
using Library.Application.Services;
using Library.Domain.Entities;
using Library.Infrastructure.InMemory;

namespace Library.Application.Tests;

public class AuthorServiceTests
{
    private static AuthorService CreateService()
    {
        var authors = new InMemoryAuthorRepository(
        [
            new Author { Id = 1, FullName = "ავტორი წიგნებით", BirthYear = 1900 },
            new Author { Id = 2, FullName = "ავტორი წიგნების გარეშე" }
        ]);
        var books = new InMemoryBookRepository(
        [
            new Book { Id = 1, Title = "პირველი წიგნი", Isbn = "9780000000011", Year = 1930, AuthorId = 1 }
        ]);
        return new AuthorService(authors, books, FixedTimeProvider.Year(2026));
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsBookCount()
    {
        var service = CreateService();

        var author = await service.GetByIdAsync(1);

        Assert.Equal(1, author.BookCount);
    }

    [Fact]
    public async Task DeleteAsync_AuthorWithBooks_ThrowsConflict()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<ConflictException>(() => service.DeleteAsync(1));
    }

    [Fact]
    public async Task DeleteAsync_AuthorWithoutBooks_RemovesAuthor()
    {
        var service = CreateService();

        await service.DeleteAsync(2);

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(2));
    }

    [Fact]
    public async Task CreateAsync_BirthYearInFuture_ThrowsBusinessRule()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.CreateAsync(new CreateAuthorRequest("მომავლის ავტორი", 2030, null)));
    }

    [Fact]
    public async Task UpdateAsync_BirthYearAfterFirstBook_ThrowsBusinessRule()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.UpdateAsync(1, new UpdateAuthorRequest("ავტორი წიგნებით", 1950, null)));
    }
}
