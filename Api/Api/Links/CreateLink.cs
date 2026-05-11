using Api.Shared;

using Domain.Links;
using FluentValidation;

namespace Api.Links;

public record CreateLinkRequest(string url, string? slug, DateTime? expires_at);

public record CreateLinkResponse(string slug, string short_url, string url, DateTime? expires_at, DateTime created_at);

public class CreateLinkRequestValidator : AbstractValidator<CreateLinkRequest>
{
    private const int MIN_SLUG_LENGTH = 3;

    public CreateLinkRequestValidator(IConfiguration configuration)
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
                .GreaterThanOrEqualTo(MIN_SLUG_LENGTH)
                .WithMessage($"slug must contain at least {MIN_SLUG_LENGTH} characters.");

            RuleFor(x => x.slug)
                .Must(slug => !reservedSubstrings.Any(r => slug!.Contains(r, StringComparison.OrdinalIgnoreCase)))
                .WithMessage("slug contains a reserved word.");
        });

        When(x => x.expires_at is not null, () =>
        {
            RuleFor(x => x.expires_at)
                .GreaterThan(DateTime.UtcNow)
                .WithMessage("must be in the future.");
        });
    }
}

public static class CreateLinkEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/links", HandleAsync);
    }

    private static async Task<IResult> HandleAsync(
        CreateLinkRequest req,
        LinkFactory linkFactory,
        IValidator<CreateLinkRequest> validator,
        HttpContext httpContext,
        CancellationToken ct)
    {
        var validationResult = await validator.ValidateAsync(req, ct);
        if (!validationResult.IsValid)
            return Results.UnprocessableEntity(validationResult.Errors);

        var result = await linkFactory.CreateNewLinkAsync(req.url, req.slug, req.expires_at, ct);
        if (result.IsError)
            return result.Error.ToErrorResult();

        var link = result.Value;
        var location = $"/{link.Slug}";
        var baseUrl = $"{httpContext.Request.Scheme}://{httpContext.Request.Host}";
        var shortUrl = $"{baseUrl}/{link.Slug}";
        var response = new CreateLinkResponse(
            slug: link.Slug,
            short_url: shortUrl,
            url: link.Url,
            expires_at: link.ExpiresAt,
            created_at: link.CreatedAt
        );
        return Results.Created(location, response);
    }
}
