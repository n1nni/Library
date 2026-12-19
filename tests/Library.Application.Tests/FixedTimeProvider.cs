namespace Library.Application.Tests;

/// <summary>„გაყინული“ დრო ტესტებისთვის: ტესტი 2030 წელსაც იგივე შედეგს მისცემს.</summary>
internal sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;

    public static FixedTimeProvider Year(int year) =>
        new(new DateTimeOffset(year, 6, 1, 12, 0, 0, TimeSpan.Zero));
}
