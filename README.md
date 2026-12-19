# Library — ბიბლიოთეკის Web API (ASP.NET Core, .NET 8)

სასწავლო პროექტი ლექცია 11-ისთვის („ვებ სერვისების შექმნა და მოხმარება“).
მონაცემები ინახება **მეხსიერებაში** (in-memory) და ყოველ გაშვებაზე თავიდან იტვირთება.
API-ს აქვს სრული CRUD ორ რესურსზე: **ავტორები** და **წიგნები**.

პროექტის მთავარი მიზანია სწორი სტრუქტურის ჩვენება: **კონტროლერში ლოგიკა არ არის.**

---

## გაშვება

```bash
dotnet restore
dotnet run --project src/Library.Api          # https://localhost:7001/swagger
dotnet test                                    # unit ტესტები
```

Visual Studio-ში გახსენით `Library.sln`, Startup project-ად აირჩიეთ `Library.Api` და დააჭირეთ F5.
მოთხოვნების გასაგზავნად ასევე გამოიყენეთ `src/Library.Api/Library.Api.http`. ფაილი მუშაობს Visual Studio-ში, ხოლო VS Code-ში REST Client გაფართოებით.

> საჭიროა .NET 8 SDK ან უფრო ახალი. თუ .NET 9 ან 10 გაქვთ, `Directory.Build.props`-ში შეგიძლიათ `net8.0` შეცვალოთ `net9.0`-ით ან `net10.0`-ით.

---

## არქიტექტურა

```
┌──────────────────────┐   HTTP: მარშრუტი, სტატუს კოდი, JSON
│  Library.Api         │   Controllers/  ErrorHandling/  Program.cs
└─────────┬────────────┘
          │ იძახებს IAuthorService / IBookService
┌─────────▼────────────┐   ბიზნეს-წესები, DTO-ები, ინტერფეისები
│  Library.Application │   Services/  Dtos/  Abstractions/  Exceptions/
└─────────┬────────────┘
          │ იცნობს მხოლოდ IAuthorRepository / IBookRepository-ს
┌─────────▼────────────┐   სად ინახება მონაცემი (ახლა — List<T> + lock)
│ Library.Infrastructure│  InMemory/  DependencyInjection.cs
└─────────┬────────────┘
┌─────────▼────────────┐   Entity-ები (Author, Book). დამოკიდებულებების გარეშე
│  Library.Domain      │
└──────────────────────┘
```

| ფენა | რა აქვს | რა **არ** აქვს |
|---|---|---|
| **Api** | `[ApiController]`, მარშრუტები, `Ok/CreatedAtAction/NoContent`, გამონაკლისის გარდაქმნა HTTP კოდად | `if`-ები ბიზნეს-წესებზე, `try/catch`, რეპოზიტორია |
| **Application** | წესები („ISBN უნიკალურია“, „ავტორს წიგნები აქვს → ვერ წაიშლება“), Entity ↔ DTO | `HttpContext`, სტატუს კოდები, `List<T>` მონაცემებით |
| **Infrastructure** | `IAuthorRepository`/`IBookRepository`-ს რეალიზაცია | ბიზნეს-წესები |
| **Domain** | `Author`, `Book` | არაფერი სხვა |

### როგორ მიდის შეცდომა კლიენტამდე

1. სერვისი ისვრის `NotFoundException` / `ConflictException` / `BusinessRuleException`.
2. `ErrorHandling/AppExceptionHandler` (`IExceptionHandler`, .NET 8) ამ გამონაკლისს გარდაქმნის **404 / 409 / 400** პასუხად. ტანში ბრუნდება `ProblemDetails`.
3. უცნობი გამონაკლისი ხდება **500**. დეტალები კლიენტს არ ეგზავნება.
4. ფორმატის შეცდომებს (DataAnnotations: `[Required]`, `[Range]`...) `[ApiController]` თვითონ აბრუნებს **400**-ით, ჯერ კიდევ action-მდე.

ამიტომ ყოველი action ერთ-ორ ხაზს შეიცავს:

```csharp
[HttpDelete("{id:int}")]
public async Task<IActionResult> Delete(int id, CancellationToken ct)
{
    await authors.DeleteAsync(id, ct);   // წესები და შეცდომები სერვისშია
    return NoContent();
}
```

---

## Endpoint-ები

| მეთოდი | URL | წარმატება | შეცდომები |
|---|---|---|---|
| GET | `/api/authors` | 200 | – |
| GET | `/api/authors/{id}` | 200 | 404 |
| GET | `/api/authors/{id}/books` | 200 | 404 |
| POST | `/api/authors` | 201 + Location | 400 |
| PUT | `/api/authors/{id}` | 204 | 400, 404 |
| DELETE | `/api/authors/{id}` | 204 | 404, 409 (აქვს წიგნები) |
| GET | `/api/books` | 200 | – |
| GET | `/api/books/{id}` | 200 | 404 |
| POST | `/api/books` | 201 + Location | 400, 409 (ISBN) |
| PUT | `/api/books/{id}` | 204 | 400, 404, 409 |
| DELETE | `/api/books/{id}` | 204 | 404 |

## ბიზნეს-წესები (სად: `Application/Services`)

| წესი | კოდი |
|---|---|
| ISBN ნორმალიზდება (`978-0-00-000001-1` გადაიქცევა `9780000000011`-ად) და უნდა იყოს უნიკალური | 409 |
| ISBN შედგება 10 ან 13 სიმბოლოსგან. ყველა ციფრია, ბოლოში დასაშვებია X | 400 |
| წიგნის ავტორი უნდა არსებობდეს | 400 |
| გამოცემის წელი მომავალში ვერ იქნება და ვერ იქნება ავტორის დაბადებამდე | 400 |
| ავტორის დაბადების წელი მომავალში ვერ იქნება და ვერ იქნება მისი პირველი წიგნის შემდეგ | 400 |
| ავტორი, რომელსაც წიგნები აქვს, ვერ წაიშლება | 409 |

---

## კოდის კითხვის რეკომენდებული თანმიმდევრობა

1. `Domain/Entities`: რა მონაცემი გვაქვს
2. `Application/Dtos`: რას ვიღებთ და რას ვაბრუნებთ (და რატომ არა Entity-ს)
3. `Application/Abstractions`: რეპოზიტორიის ინტერფეისები
4. `Application/Services/BookService.cs`: ყველა წესი ერთ ადგილზე
5. `Infrastructure/InMemory`: `lock` და ასლების დაბრუნება (ლექცია 9: საზიარო რესურსები)
6. `Api/Controllers`: რამდენად „თხელია“
7. `Api/ErrorHandling/AppExceptionHandler.cs` და `Program.cs`
8. `tests/`: სერვისის ტესტი HTTP-ის გარეშე

## განსახილველი კითხვები

- რატომ აბრუნებს in-memory რეპოზიტორია **ასლს** და არა შენახულ ობიექტს? რა მოხდებოდა, თუ სერვისი `book.Title = ...` ცვლილებას `UpdateAsync`-ის გარეშე გააკეთებდა?
- `BookService.CreateAsync` ჯერ ამოწმებს ISBN-ს და მერე ამატებს. რა მოხდება, თუ ორი მოთხოვნა ერთდროულად მოვა იგივე ISBN-ით? როგორ წყვეტს ამას ბაზის unique index? (დავალება 5)
- რატომ არის არარსებული ავტორი წიგნის შექმნისას **400** და არა **404**?
- რატომ ვაწვდით სერვისს `TimeProvider`-ს და არ ვიყენებთ `DateTime.Now`-ს?

---

## დავალებები სტუდენტებისთვის

იხ. [TASKS.md](TASKS.md): 5 დავალება, რომლებიც ამ პროექტს აფართოებს.
