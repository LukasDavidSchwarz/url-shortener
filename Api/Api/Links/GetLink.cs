using Api.Shared;
using Domain;
using FastEndpoints;

namespace Api.Links;

public record GetLinkRequest(string slug);
public record GetLinkResponse(string slug, string short_url, string url, DateTime expires_at, DateTime created_at);

public class GetLinkEndpoint(ILinkReadRepository linkReadRepository) : Endpoint<GetLinkRequest, GetLinkResponse>
{
    public override void Configure()
    {
        Get("api/links/{slug}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(GetLinkRequest req, CancellationToken ct)
    {
        var link = await linkReadRepository.FindLinkAsync(req.slug, ct);
        if (link is null)
        {
            await Send.ErrorAsync(new NoMatchingLinkForSlugError(), ct);
            return;
        }

        var baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";
        var shortUrl = $"{baseUrl}/{link.Slug}";
        await Send.OkAsync(new GetLinkResponse(
            slug: link.Slug,
            short_url: shortUrl,
            url: link.Url,
            expires_at: link.ExpiresAt,
            created_at: link.CreatedAt
        ), cancellation: ct);
    }
}
