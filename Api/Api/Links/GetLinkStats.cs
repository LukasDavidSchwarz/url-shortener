using Api.Shared;

using Domain.Links;

namespace Api.Links;

public record GetLinkStatsResponse(
    string slug,
    int total_clicks,
    IReadOnlyList<ClicksPerDay> clicks_per_day,
    IReadOnlyList<TopReferrer> top_referrers,
    IReadOnlyList<TopUserAgent> top_user_agents);

public static class GetLinkStatsEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/links/{slug}/stats", HandleAsync);
    }

    private static async Task<IResult> HandleAsync(
        string slug,
        LinkStatFactory linkStatFactory,
        CancellationToken ct)
    {
        var result = await linkStatFactory.CreateAsync(slug, ct);
        if (result.IsError)
            return result.Error.ToErrorResult();

        var stats = result.Value;
        return Results.Ok(new GetLinkStatsResponse(
            stats.Slug,
            stats.TotalClicks,
            stats.ClicksPerDay,
            stats.TopReferrers,
            stats.TopUserAgents
        ));
    }
}
