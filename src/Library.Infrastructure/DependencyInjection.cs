using Library.Application.Abstractions;
using Library.Infrastructure.InMemory;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Infrastructure;

public static class DependencyInjection
{
    /// <summary>
    /// In-memory საცავების რეგისტრაცია. Singleton — რომ მონაცემი მოთხოვნებს შორის შენარჩუნდეს.
    /// ფაბრიკით ვარეგისტრირებთ, რადგან კონსტრუქტორს seed მონაცემი სჭირდება.
    /// დავალება 5: აქვე გაჩნდება AddEfCoreInfrastructure(...) და Program.cs-ში მხოლოდ ერთი ხაზი შეიცვლება.
    /// </summary>
    public static IServiceCollection AddInMemoryInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<IAuthorRepository>(_ => new InMemoryAuthorRepository(SeedData.Authors()));
        services.AddSingleton<IBookRepository>(_ => new InMemoryBookRepository(SeedData.Books()));
        return services;
    }
}
