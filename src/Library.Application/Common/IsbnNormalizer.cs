using Library.Application.Exceptions;

namespace Library.Application.Common;

/// <summary>
/// ISBN-ის ნორმალიზება: "978-9941-0-1234-5" → "9789941012345".
/// ასე ერთი და იგივე წიგნი დეფისებით და დეფისების გარეშე დუბლიკატად აღმოჩნდება.
/// </summary>
public static class IsbnNormalizer
{
    public static string Normalize(string raw)
    {
        var chars = raw
            .Where(c => c != '-' && c != ' ')
            .Select(char.ToUpperInvariant)
            .ToArray();

        var isbn = new string(chars);

        if (isbn.Length is not (10 or 13))
            throw new BusinessRuleException("ISBN უნდა შედგებოდეს 10 ან 13 სიმბოლოსგან (დეფისების გარეშე).");

        // ყველა სიმბოლო ციფრია; ბოლო სიმბოლო შეიძლება იყოს X (ISBN-10)
        var body = isbn[..^1];
        var last = isbn[^1];
        if (!body.All(char.IsAsciiDigit) || !(char.IsAsciiDigit(last) || last == 'X'))
            throw new BusinessRuleException("ISBN შეიძლება შეიცავდეს მხოლოდ ციფრებს (ბოლოში დასაშვებია X).");

        return isbn;
    }
}
