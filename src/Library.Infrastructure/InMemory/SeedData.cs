using Library.Domain.Entities;

namespace Library.Infrastructure.InMemory;

/// <summary>
/// საწყისი მონაცემები. ყოველი გაშვებისას თავიდან იტვირთება — მეხსიერება სერვერის გაჩერებისას იშლება.
/// ISBN-ები სასწავლო (გამოგონილი) ნომრებია.
/// </summary>
public static class SeedData
{
    public static IReadOnlyList<Author> Authors() =>
    [
        new() { Id = 1, FullName = "ილია ჭავჭავაძე",     BirthYear = 1837, Country = "საქართველო" },
        new() { Id = 2, FullName = "ვაჟა-ფშაველა",       BirthYear = 1861, Country = "საქართველო" },
        new() { Id = 3, FullName = "მიხეილ ჯავახიშვილი", BirthYear = 1880, Country = "საქართველო" },
        new() { Id = 4, FullName = "ჭაბუა ამირეჯიბი",     BirthYear = 1921, Country = "საქართველო" },
        new() { Id = 5, FullName = "ნოდარ დუმბაძე",       BirthYear = 1928, Country = "საქართველო" },
        new() { Id = 6, FullName = "ოთარ ჭილაძე",         BirthYear = 1933, Country = "საქართველო" },
        // ავტორი წიგნების გარეშე — მასზე DELETE წარმატებით სრულდება (204)
        new() { Id = 7, FullName = "ნიკო ლორთქიფანიძე",  BirthYear = 1880, Country = "საქართველო" },
    ];

    public static IReadOnlyList<Book> Books() =>
    [
        new() { Id = 1,  Title = "კაცია-ადამიანი?!",                Isbn = "9780000000011", Year = 1863, Genre = "მოთხრობა", AuthorId = 1 },
        new() { Id = 2,  Title = "ოთარაანთ ქვრივი",                 Isbn = "9780000000028", Year = 1887, Genre = "მოთხრობა", AuthorId = 1 },
        new() { Id = 3,  Title = "ალუდა ქეთელაური",                 Isbn = "9780000000035", Year = 1888, Genre = "პოემა",    AuthorId = 2 },
        new() { Id = 4,  Title = "სტუმარ-მასპინძელი",               Isbn = "9780000000042", Year = 1893, Genre = "პოემა",    AuthorId = 2 },
        new() { Id = 5,  Title = "ჯაყოს ხიზნები",                   Isbn = "9780000000059", Year = 1925, Genre = "რომანი",   AuthorId = 3 },
        new() { Id = 6,  Title = "დათა თუთაშხია",                   Isbn = "9780000000066", Year = 1975, Genre = "რომანი",   AuthorId = 4 },
        new() { Id = 7,  Title = "მე, ბებია, ილიკო და ილარიონი",    Isbn = "9780000000073", Year = 1960, Genre = "რომანი",   AuthorId = 5 },
        new() { Id = 8,  Title = "მარადისობის კანონი",              Isbn = "9780000000080", Year = 1978, Genre = "რომანი",   AuthorId = 5 },
        new() { Id = 9,  Title = "გზაზე ერთი კაცი მიდიოდა",         Isbn = "9780000000097", Year = 1973, Genre = "რომანი",   AuthorId = 6 },
    ];
}
