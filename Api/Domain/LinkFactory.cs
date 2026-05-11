namespace Domain;

public class LinkFactory(ILinkWriteRepository writeRepository)
{
    public async Task<Result<Link>> CreateNewLinkAsync(string url,
        string slug,
        DateTime expiresAt,
        CancellationToken ct = default)
    {
        // TODO: handle slug being null by generating it
        
        var createdAt = DateTime.UtcNow;
        var link = new Link
        {
            Slug = slug,
            Url = url,
            ExpiresAt = expiresAt,
            CreatedAt = createdAt,
            IsDeactivated = false,
        };

        if (!await writeRepository.TryCreateAsync(link, ct))
        {
            return new LinkIsAlreadyPresentError();
        }

        return link;
    }
}

public record LinkIsAlreadyPresentError() : Error(409);
