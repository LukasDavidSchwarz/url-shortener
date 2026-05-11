using Api.Shared;

using Domain.Links;

namespace Api.Links;

public record GetLinkResponse(string slug, string short_url, string url, DateTime? expires_at, DateTime created_at);

public static class GetLinkEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/links/{slug}", HandleAsync);
    }

    private static async Task<IResult> HandleAsync(
        string slug,
        ILinkReadRepository linkReadRepository,
        HttpContext httpContext,
        CancellationToken ct)
    {
        var link = await linkReadRepository.FindLinkAsync(slug, ct);
        if (link is null)
            return new NoMatchingLinkForSlugError().ToErrorResult();

        var baseUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}";
        var shortUrl = $"{baseUrl}/{link.Slug}";
        return Results.Ok(new GetLinkResponse(
            slug: link.Slug,
            short_url: shortUrl,
            url: link.Url,
            expires_at: link.ExpiresAt,
            created_at: link.CreatedAt
        ));
    }
}
