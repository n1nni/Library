namespace Library.Domain.Entities;

/// <summary>ავტორი. Entity — ასე ინახება „ბაზაში“; კლიენტს პირდაპირ არ ეგზავნება.</summary>
public class Author
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public int? BirthYear { get; set; }
    public string? Country { get; set; }
}
