using Domain;
using FastEndpoints;
using FluentValidation;

namespace Api.Links;

public record CreateLinkRequest(string url, string slug, DateTime expires_at);

public record CreateLinkResponse(string slug, string short_url, string url, DateTime expires_at, DateTime created_at);

public class CreateLinkRequestValidator : Validator<CreateLinkRequest>
{
    public CreateLinkRequestValidator(ILinkRepository linkRepository, IConfiguration configuration)
    {
        string[] reservedSubstrings = configuration.GetSection("ReservedSlugSubstrings").Get<string[]>() ?? [];

        RuleFor(x => x.url)
            .NotEmpty()
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out var uri)
                         && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            .WithMessage("url must be a valid HTTP or HTTPS URL.");

        RuleFor(x => x.slug)
            .NotEmpty()
            .Matches(@"^[a-zA-Z0-9_-]+$")
            .WithMessage("slug must only contain URL-safe characters (letters, digits, hyphens, underscores).");

        RuleFor(x => x.slug)
            .Must(slug => !reservedSubstrings.Any(r => slug.Contains(r, StringComparison.OrdinalIgnoreCase)))
            .WithMessage("slug contains a reserved word.");

        RuleFor(x => x.expires_at)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("must be in the future.");
    }
}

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

    public override async Task HandleAsync(CreateLinkRequest req, CancellationToken ct)
    {
        var createdAt = DateTime.UtcNow;
        var link = new Link
        {
            Slug = req.slug,
            Url = req.url,
            ExpiresAt = req.expires_at,
            CreatedAt = createdAt
        };

        if (!await _linkRepository.TryCreateAsync(link, ct))
        {
            await Send.ErrorsAsync(StatusCodes.Status409Conflict, ct);
            return;
        }

        var location = $"/{req.slug}";
        var baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";
        var shortUrl = $"{baseUrl}/{req.slug}";
        var response = new CreateLinkResponse(
            slug: link.Slug,
            short_url: shortUrl,
            url: link.Url,
            expires_at: link.ExpiresAt,
            created_at: link.CreatedAt
        );
        await Send.CreatedAtAsync(endpointName: location, responseBody: response, cancellation: ct);
    }
}
