using Api.Shared;
using Domain;
using FastEndpoints;

namespace Api.Links;

public record GetLinkStatsRequest(string slug);
public record GetLinkStatsResponse(
    string slug,
    int total_clicks,
    IReadOnlyList<ClicksPerDay> clicks_per_day,
    IReadOnlyList<TopReferrer> top_referrers,
    IReadOnlyList<TopUserAgent> top_user_agents);

public class GetLinkStatsEndpoint(LinkStatFactory linkStatFactory) : Endpoint<GetLinkStatsRequest, GetLinkStatsResponse>
{
    public override void Configure()
    {
        Get("api/links/{slug}/stats");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetLinkStatsRequest req, CancellationToken ct)
    {
        var result = await linkStatFactory.CreateAsync(req.slug, ct);
        if (result.IsError)
        {
            await Send.ErrorAsync(result.Error, ct: ct);
            return;
        }

        var stats = result.Value;
        await Send.OkAsync(new GetLinkStatsResponse(
            stats.Slug,
            stats.TotalClicks,
            stats.ClicksPerDay,
            stats.TopReferrers,
            stats.TopUserAgents
        ), cancellation: ct);
    }
}
