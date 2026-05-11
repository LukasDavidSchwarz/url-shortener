namespace Domain;

public class LinkRedirector(ILinkReadRepository linkReadRepository)
{
    public async Task<Result<string>> TryRedirect(string slug, CancellationToken ct = default)
    {
        var link = await linkReadRepository.FindLinkAsync(slug, ct);
        
        if (link == null)
        {
            return new NoMatchingLinkForSlugError();
        }
        
        if (link.ExpiresAt > DateTime.UtcNow)
        {
            return new LinkExpiredError();
        }
        
        //TODO: log redirect non blocking
        
        return link.Url;
    }
}

public record NoMatchingLinkForSlugError() : Error(404);
public record LinkExpiredError() : Error(410);
