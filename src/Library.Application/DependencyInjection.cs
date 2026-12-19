using Library.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Library.Application;

public static class DependencyInjection
{
    /// <summary>Application ფენის სერვისების რეგისტრაცია. Program.cs-ში: builder.Services.AddApplication();</summary>
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // TimeProvider (.NET 8): „ახლანდელი დრო“ ინექციით — ტესტებში ფიქსირებულ თარიღს ვაწვდით.
        services.TryAddSingleton(TimeProvider.System);

        services.AddScoped<IAuthorService, AuthorService>();
        services.AddScoped<IBookService, BookService>();
        return services;
    }
}
