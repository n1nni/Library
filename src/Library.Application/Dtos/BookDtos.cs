using System.ComponentModel.DataAnnotations;

namespace Library.Application.Dtos;

/// <summary>რას ვაბრუნებთ. AuthorName — მოხერხებულობისთვის, რომ კლიენტს მეორე მოთხოვნა არ დასჭირდეს.</summary>
public record BookDto(
    int Id,
    string Title,
    string Isbn,
    int Year,
    string? Genre,
    int AuthorId,
    string AuthorName);

/// <summary>რას ვიღებთ შექმნისას. ISBN შეიძლება დეფისებით მოვიდეს — სერვისი ნორმალიზებას უკეთებს.</summary>
public record CreateBookRequest(
    [Required, StringLength(200, MinimumLength = 1)] string Title,
    [Required, StringLength(17, MinimumLength = 10)] string Isbn,
    [Range(1450, 2100)] int Year,
    [StringLength(50)] string? Genre,
    [Range(1, int.MaxValue)] int AuthorId);

/// <summary>რას ვიღებთ სრული განახლებისას (PUT).</summary>
public record UpdateBookRequest(
    [Required, StringLength(200, MinimumLength = 1)] string Title,
    [Required, StringLength(17, MinimumLength = 10)] string Isbn,
    [Range(1450, 2100)] int Year,
    [StringLength(50)] string? Genre,
    [Range(1, int.MaxValue)] int AuthorId);
