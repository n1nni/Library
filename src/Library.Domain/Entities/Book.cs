namespace Library.Domain.Entities;

/// <summary>წიგნი. AuthorId მიუთითებს <see cref="Author"/>-ზე.</summary>
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;

    /// <summary>ნორმალიზებული ISBN: მხოლოდ ციფრები (ბოლოში შეიძლება X), დეფისების გარეშე.</summary>
    public string Isbn { get; set; } = string.Empty;

    public int Year { get; set; }
    public string? Genre { get; set; }
    public int AuthorId { get; set; }
}
