namespace Domain.Links;

public record ClicksPerDay(DateOnly Date, int Count);
public record TopReferrer(string Referrer, int Count);
public record TopUserAgent(string UserAgent, int Count);

public class LinkStats
{
    public required string Slug { get; init; }
    public required int TotalClicks { get; init; }
    public required IReadOnlyList<ClicksPerDay> ClicksPerDay { get; init; }
    public required IReadOnlyList<TopReferrer> TopReferrers { get; init; }
    public required IReadOnlyList<TopUserAgent> TopUserAgents { get; init; }
}
