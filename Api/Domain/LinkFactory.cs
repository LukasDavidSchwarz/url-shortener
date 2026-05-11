using System.Security.Cryptography;
using Microsoft.Extensions.Logging;

namespace Domain;

public class LinkFactory(ILinkWriteRepository writeRepository,
    ILinkReadRepository readRepository,
    ILogger<LinkFactory> logger)
{
    private const int GENERATED_SLUG_LENGTH = 7;
    private const int MAX_GENERATION_RETRIES = 10;
    private static readonly char[] _slugChars =
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789".ToCharArray();

    public async Task<Result<Link>> CreateNewLinkAsync(string url,
        string? slug,
        DateTime expiresAt,
        CancellationToken ct = default)
    {
        string resolvedSlug = string.IsNullOrEmpty(slug)
            ? await GenerateUniqueSlugAsync(ct)
            : slug;

        var link = new Link
        {
            Slug = resolvedSlug,
            Url = url,
            ExpiresAt = expiresAt,
            CreatedAt = DateTime.UtcNow,
            IsDeactivated = false,
        };

        if (!await writeRepository.TryCreateAsync(link, ct))
            return new LinkIsAlreadyPresentError();

        return link;
    }

    private async Task<string> GenerateUniqueSlugAsync(CancellationToken ct)
    {
        for (var attempt = 0; attempt < MAX_GENERATION_RETRIES; attempt++)
        {
            string slug = GenerateSlug(GENERATED_SLUG_LENGTH + attempt);
            if (await readRepository.FindLinkAsync(slug, ct) is null)
            {
                return slug;
            }
            else
            {
                logger.LogWarning("Slug generation encountered collision on attempt {Attempt} with slug {Slug}.", 
                    attempt, slug);
            }
        }

        throw new InvalidOperationException($"Failed to generate a unique slug after {MAX_GENERATION_RETRIES} attempts.");
    }

    private static string GenerateSlug(int slugLength)
    {
        var chars = new char[slugLength];
        for (var i = 0; i < slugLength; i++)
            chars[i] = _slugChars[RandomNumberGenerator.GetInt32(_slugChars.Length)];
        return new string(chars);
    }
}

public record LinkIsAlreadyPresentError() : Error(409);
