using Api.Shared;
using Domain;
using FastEndpoints;
using FluentValidation;

namespace Api.Links;

public record CreateLinkRequest(string url, string? slug, DateTime expires_at);

public record CreateLinkResponse(string slug, string short_url, string url, DateTime expires_at, DateTime created_at);

public class CreateLinkRequestValidator : Validator<CreateLinkRequest>
{
    private const int MIN_SLUG_LENGTH = 3;

    public CreateLinkRequestValidator(ILinkWriteRepository linkWriteRepository, IConfiguration configuration)
    {
        string[] reservedSubstrings = configuration.GetSection("ReservedSlugSubstrings").Get<string[]>() ?? [];

        RuleFor(x => x.url)
            .NotEmpty()
            .Must(url => Uri.TryCreate(url, UriKind.Absolute, out var uri)
                         && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps))
            .WithMessage("url must be a valid HTTP or HTTPS URL.");

        When(x => x.slug is not null, () =>
        {
            RuleFor(x => x.slug)
                .Matches(@"^[a-zA-Z0-9_-]+$")
                .WithMessage("slug must only contain URL-safe characters (letters, digits, hyphens, underscores).");
            
            RuleFor(x => x.slug!.Length)
                .GreaterThan(MIN_SLUG_LENGTH)
                .WithMessage($"slug must contain at least {MIN_SLUG_LENGTH} characters.");

            RuleFor(x => x.slug)
                .Must(slug => !reservedSubstrings.Any(r => slug!.Contains(r, StringComparison.OrdinalIgnoreCase)))
                .WithMessage("slug contains a reserved word.");
        });

        RuleFor(x => x.expires_at)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("must be in the future.");
    }
}

public class CreateLinkEndpoint : Endpoint<CreateLinkRequest, CreateLinkResponse>
{
    private readonly LinkFactory _linkFactory;

    public CreateLinkEndpoint(LinkFactory linkFactory)
    {
        _linkFactory = linkFactory;
    }
    
    public override void Configure()
    {
        Post("/api/links");
        AllowAnonymous();
    }

    public override async Task HandleAsync(CreateLinkRequest req, CancellationToken ct)
    {
        var result = await _linkFactory.CreateNewLinkAsync(req.url, req.slug, req.expires_at, ct);
        if (result.IsError)
        {
            await Send.ErrorAsync(result.Error, ct);
            return;
        }

        var link = result.Value;
        var location = $"/{link.Slug}";
        var baseUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";
        var shortUrl = $"{baseUrl}/{link.Slug}";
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
