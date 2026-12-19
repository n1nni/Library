using System.ComponentModel.DataAnnotations;

namespace Library.Application.Dtos;

// DTO = API-ს კონტრაქტი. Entity (Author) კლიენტს პირდაპირ არ ეგზავნება.
// DataAnnotations ამოწმებს ფორმატს ([ApiController] არავალიდურზე ავტომატურად აბრუნებს 400-ს);
// ბიზნეს-წესები (მაგ. „ავტორს წიგნები აქვს“) სერვისშია.

/// <summary>რას ვაბრუნებთ.</summary>
public record AuthorDto(int Id, string FullName, int? BirthYear, string? Country, int BookCount);

/// <summary>რას ვიღებთ შექმნისას.</summary>
public record CreateAuthorRequest(
    [Required, StringLength(100, MinimumLength = 2)] string FullName,
    [Range(1000, 2100)] int? BirthYear,
    [StringLength(60)] string? Country);

/// <summary>რას ვიღებთ სრული განახლებისას (PUT).</summary>
public record UpdateAuthorRequest(
    [Required, StringLength(100, MinimumLength = 2)] string FullName,
    [Range(1000, 2100)] int? BirthYear,
    [StringLength(60)] string? Country);
