using Domain;
using FastEndpoints;

namespace Api.Links;

public record CreateLinkRequest(string url, string slug, DateTime expires_at);

public record CreateLinkResponse(string slug, string short_url, string url, DateTime expires_at, DateTime created_at);

public class CreateLinkEndpoint : Endpoint<CreateLinkRequest, CreateLinkResponse>
{
    private readonly ILinkRepository _linkRepository;

    public CreateLinkEndpoint(ILinkRepository linkRepository)
    {
        _linkRepository = linkRepository;
    }
    
    public override void Configure()
    {
        Post("/api/links");
        AllowAnonymous();
    }

    public override async Task<CreateLinkResponse> ExecuteAsync(CreateLinkRequest req, CancellationToken ct)
    {
        var createdAt = DateTime.UtcNow;
        var link = new Link
        {
            Slug = req.slug,
            Url = req.url,
            ExpiresAt = req.expires_at,
            CreatedAt = createdAt
        };

        await _linkRepository.CreateAsync(link, ct);

        var baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";
        var shortUrl = $"{baseUrl}/{req.slug}";
        var response = new CreateLinkResponse(
            slug: link.Slug,
            short_url: shortUrl,
            url: link.Url,
            expires_at: link.ExpiresAt,
            created_at: link.CreatedAt
        );

        HttpContext.Response.Headers.Location = $"/{req.slug}";
        HttpContext.Response.StatusCode = 201;
        return response;
    }
}
