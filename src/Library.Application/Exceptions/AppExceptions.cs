namespace Library.Application.Exceptions;

/// <summary>
/// აპლიკაციის (ბიზნეს) შეცდომების საბაზო კლასი.
/// სერვისი ისვრის ამ გამონაკლისებს და არ იცის HTTP სტატუს კოდებზე —
/// მათ HTTP პასუხად Api ფენის AppExceptionHandler აქცევს.
/// </summary>
public abstract class AppException : Exception
{
    protected AppException(string message) : base(message) { }
}

/// <summary>რესურსი ვერ მოიძებნა → 404.</summary>
public sealed class NotFoundException : AppException
{
    public NotFoundException(string resource, object key)
        : base($"{resource} (Id = {key}) ვერ მოიძებნა.") { }
}

/// <summary>ოპერაცია ეწინააღმდეგება არსებულ მდგომარეობას (მაგ. დუბლიკატი ISBN) → 409.</summary>
public sealed class ConflictException : AppException
{
    public ConflictException(string message) : base(message) { }
}

/// <summary>მონაცემი ფორმატით სწორია, მაგრამ ბიზნეს-წესს არღვევს → 400.</summary>
public sealed class BusinessRuleException : AppException
{
    public BusinessRuleException(string message) : base(message) { }
}
