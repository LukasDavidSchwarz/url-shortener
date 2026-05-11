using Domain.Clicks;
using Domain.Shared;

namespace Domain.Links;

public class LinkStatFactory(ILinkReadRepository linkReadRepository, IClickReadRepository clickReadRepository)
{
    public async Task<Result<LinkStats>> CreateAsync(string slug, CancellationToken ct = default)
    {
        var link = await linkReadRepository.FindLinkAsync(slug, ct);
        if (link == null)
        {
            return new NoMatchingLinkForSlugError();
        }

        var clicks = await clickReadRepository.GetClicksForSlugAsync(slug, ct);

        var clicksPerDay = clicks
            .GroupBy(c => DateOnly.FromDateTime(c.CreatedAt))
            .Select(g => new ClicksPerDay(g.Key, g.Count()))
            .OrderByDescending(c => c.Date)
            .ToList();

        var topReferrers = clicks
            .GroupBy(c => c.Referrer)
            .Select(g => new TopReferrer(g.Key, g.Count()))
            .OrderByDescending(r => r.Count)
            .ToList();

        var topUserAgents = clicks
            .GroupBy(c => c.UserAgent)
            .Select(g => new TopUserAgent(g.Key, g.Count()))
            .OrderByDescending(u => u.Count)
            .ToList();

        return new LinkStats
        {
            Slug = slug,
            TotalClicks = clicks.Count,
            ClicksPerDay = clicksPerDay,
            TopReferrers = topReferrers,
            TopUserAgents = topUserAgents
        };
    }
}
