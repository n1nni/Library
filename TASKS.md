# დავალებები: Library Web API-ს გაფართოება

**ზოგადი წესი ყველა დავალებისთვის:** ლოგიკა კონტროლერში არ უნდა იყოს. კონტროლერის action იღებს მოთხოვნას, იძახებს სერვისს და აბრუნებს სტატუს კოდს.
ახალი ბიზნეს-წესი იწერება `Application/Services`-ში, ახალი მონაცემის შენახვა `Infrastructure`-ში, ხოლო ახალი შეცდომის ტიპი `Application/Exceptions`-ში (ასეთის საჭიროების შემთხვევაში დაამატეთ `AppExceptionHandler`-შიც).

ყოველი ახალი endpoint დაამატეთ `Library.Api.http`-ში: წარმატებული შემთხვევით და მინიმუმ ერთი შეცდომით.

---

## დავალება 1 · ფილტრაცია, დახარისხება და პაგინაცია

`GET /api/books` ახლა ყველა წიგნს ერთად აბრუნებს. გააფართოვეთ:

```
GET /api/books?search=კაცი&genre=რომანი&authorId=5&yearFrom=1950&yearTo=1980
              &sortBy=year&desc=true&page=1&pageSize=5
```

**მოთხოვნები**
- შექმენით `BookQuery` DTO (`Application/Dtos`) და კონტროლერში მიიღეთ `[FromQuery] BookQuery query`.
- ვალიდაცია DataAnnotations-ით: `page ≥ 1`, `1 ≤ pageSize ≤ 50`, `sortBy` ∈ {`title`, `year`, `author`}. თუ `yearFrom > yearTo`, სერვისმა უნდა დააბრუნოს `BusinessRuleException`.
- `search` ეძებს სათაურში, რეგისტრის გაუთვალისწინებლად.
- პასუხი: `PagedResult<BookDto>` ველებით `Items`, `Page`, `PageSize`, `TotalCount`, `TotalPages`.
- ფილტრაცია და დახარისხება სერვისშია (LINQ). კონტროლერი მხოლოდ გადასცემს `query`-ს.

**შეფასება:** კომბინირებული ფილტრები სწორად მუშაობს. `TotalCount` ითვლის ფილტრის შემდეგ, პაგინაციამდე. `pageSize=100` აბრუნებს 400-ს.

---

## დავალება 2 · ახალი რესურსი: მკითხველები და წიგნის გატანა

დაამატეთ მკითხველი (`Member`) და გატანა (`Loan`) **ყველა ფენაში**: Domain, Application, Infrastructure, Api.

```
GET    /api/members              POST /api/members
GET    /api/members/{id}/loans   (აქტიური და დასრულებული)
POST   /api/loans                { "bookId": 3, "memberId": 1 }  → 201
POST   /api/loans/{id}/return                                     → 204
```

**ბიზნეს-წესები (სერვისში!)**
- `Book`-ს დაემატება `CopiesTotal` (seed-ში 1–3). წიგნის გატანა შეიძლება, თუ `CopiesTotal − აქტიური გატანები > 0`. სხვა შემთხვევაში 409.
- ერთ მკითხველს ერთდროულად მაქსიმუმ 3 აქტიური გატანა აქვს. მეოთხე მცდელობა აბრუნებს 409-ს.
- იგივე წიგნი იგივე მკითხველს ორჯერ ვერ გაეტანება. ესეც 409.
- `DueDate = LoanedAt + 14 დღე`. დრო აიღეთ `TimeProvider`-იდან და არა `DateTime.Now`-დან.
- უკვე დაბრუნებული წიგნის ხელახლა დაბრუნება აბრუნებს 409-ს.
- წიგნი, რომელიც აქტიურ გატანაშია, ვერ წაიშლება (`DELETE /api/books/{id}` → 409). ეს წესი `BookService`-ში უნდა დაემატოს.

**შეფასება:** ყველა წესი სერვისშია. `LoansController` ისეთივე „თხელია“, როგორც `BooksController`. In-memory საცავი lock-ით არის დაცული.

---

## დავალება 3 · Unit ტესტები

`tests/Library.Application.Tests`-ში უკვე არის 11 ტესტი. დაამატეთ **მინიმუმ 10** ახალი:

- `IsbnNormalizer`: `[Theory]` + `[InlineData]` სწორი და არასწორი ISBN-ებისთვის (დეფისები, ჰარები, `X` ბოლოში და შუაში, 9 და 14 სიმბოლო).
- დავალება 2-ის ყველა ბიზნეს-წესი: 3-გატანის ლიმიტი, ასლების ამოწურვა, `DueDate` გამოთვლა `FixedTimeProvider`-ით, ორჯერ დაბრუნება.
- დავალება 1-ის `PagedResult`: `TotalPages` (მაგ. 9 წიგნი / 5 = 2), ბოლო გვერდი, ცარიელი შედეგი.
- **ბონუსი:** ინტეგრაციული ტესტი `WebApplicationFactory<Program>`-ით (პაკეტი `Microsoft.AspNetCore.Mvc.Testing`). შეამოწმეთ, რომ `POST /api/books` დუბლიკატ ISBN-ზე აბრუნებს **409**-ს და `application/problem+json`-ს.

**შეფასება:** ტესტების სახელები მიჰყვება `მეთოდი_სიტუაცია_შედეგი` ფორმატს. თითო ტესტი ამოწმებს ერთ რამეს. `dotnet test` მწვანეა.

---

## დავალება 4 · კლიენტი HttpClient-ით

ახალი კონსოლის პროექტი `src/Library.Client`, რომელიც API-ს მოიხმარს.

```bash
dotnet new console -n Library.Client -o src/Library.Client
dotnet sln add src/Library.Client
dotnet add src/Library.Client package Microsoft.Extensions.Http
```

**მოთხოვნები**
- `Host.CreateApplicationBuilder(args)` + `builder.Services.AddHttpClient<LibraryApiClient>(...)` (typed client). `BaseAddress` აიღეთ `appsettings.json`-იდან.
- `LibraryApiClient`-ს აქვს მეთოდები `GetBooksAsync`, `GetBookAsync(id)` (404 → `null`), `CreateBookAsync`, `DeleteBookAsync` და `GetAuthorsAsync`.
- DTO-ები ხელახლა არ დაწეროთ: დაამატეთ `ProjectReference` `Library.Application`-ზე ან გამოყავით ისინი ცალკე `Library.Contracts` პროექტში (უკეთესი ვარიანტი, Blazor-იც გამოიყენებს).
- მენიუ: 1 სია · 2 ძებნა Id-ით · 3 დამატება · 4 წაშლა · 0 გასვლა.
- შეცდომები: 400-ზე წაიკითხეთ `ValidationProblemDetails` ან `ProblemDetails` და დაბეჭდეთ `errors`/`detail`. 409-ზე დაბეჭდეთ `detail`. თუ API არ არის გაშვებული (`HttpRequestException`), დაბეჭდეთ გასაგები შეტყობინება და პროგრამა არ უნდა გაჩერდეს.

**შეფასება:** `new HttpClient()` არსად არ არის. სტატუს კოდები მოწმდება. ყველა გამოძახება `await`-ით არის, `.Result` არსად.

---

## დავალება 5 · EF Core + SQLite: არქიტექტურის გამოცდა

ჩაანაცვლეთ in-memory საცავი ბაზით ისე, რომ **Application და Api ფენებში არცერთი ხაზი არ შეიცვალოს**, `Program.cs`-ის ერთი ხაზის გარდა.

```bash
dotnet add src/Library.Infrastructure package Microsoft.EntityFrameworkCore.Sqlite --version 8.*
dotnet add src/Library.Infrastructure package Microsoft.EntityFrameworkCore.Design --version 8.*
```

**მოთხოვნები**
- `Infrastructure/Persistence/LibraryDbContext.cs`: `DbSet<Author>`, `DbSet<Book>`. კონფიგურაცია Fluent API-ით:
  - `Book.Isbn` → **unique index**
  - `Book.AuthorId` → FK `DeleteBehavior.Restrict`
  - სიგრძეები DTO-ების შესაბამისად
- `EfAuthorRepository`, `EfBookRepository`, რომლებიც იმავე ინტერფეისებს ახორციელებს. წაკითხვისას გამოიყენეთ `AsNoTracking()`.
- Seed: `HasData(...)` `SeedData`-დან ან `EnsureCreated` + შევსება გაშვებისას.
- `AddEfCoreInfrastructure(string connectionString)` გაფართოება და `Program.cs`-ში ერთი ხაზის შეცვლა:
  `builder.Services.AddEfCoreInfrastructure(builder.Configuration.GetConnectionString("Library")!);`
- მიგრაცია: `dotnet ef migrations add Initial -p src/Library.Infrastructure -s src/Library.Api`
- რეპოზიტორიები რეგისტრირდება **Scoped**-ად (DbContext Scoped-ია). დაასაბუთეთ README-ში, რატომ არ შეიძლება Singleton.
- იპოვეთ race condition ISBN-ის შემოწმებაში (README-ს „განსახილველი კითხვები“): დაიჭირეთ `DbUpdateException` unique index-ის დარღვევისას და გარდაქმენით `ConflictException`-ად.

**შეფასება:** `git diff`-ში `Library.Application/` და `Library.Api/Controllers/` უცვლელია. მონაცემი სერვერის გადატვირთვის შემდეგაც რჩება. ყველა ძველი ტესტი კვლავ მწვანეა.

---

### ჩაბარება

- თითო დავალება ცალკე branch-ზე (`task-1-paging`, ...) და Pull Request-ით `main`-ში.
- PR-ის აღწერაში: რა დაემატა, რომელ ფენაში და `.http` ფაილის ახალი მოთხოვნები.
- რეკომენდებული რიგი: 1 → 2 → 3 → 4 → 5. დავალება 3 იყენებს 1-ს და 2-ს. დავალება 5 ყველაზე კარგად აჩვენებს, რატომ ღირდა ფენებად დაყოფა.
