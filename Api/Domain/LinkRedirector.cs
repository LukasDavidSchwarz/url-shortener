namespace Domain;

public class LinkRedirector(ILinkReadRepository linkReadRepository,
    IClickWriteRepository clickWriteRepository)
{
    public async Task<Result<string>> TryRedirect(string slug,
        string referrer,
        string userAgent,
        CancellationToken ct = default)
    {
        var link = await linkReadRepository.FindLinkAsync(slug, ct);
        if (link == null)
        {
            return new NoMatchingLinkForSlugError();
        }
        if (link.IsDeactivated)
        {
            return new LinkIsDeactivatedError();
        }

        var utcNow = DateTime.UtcNow;
        if (link.ExpiresAt > utcNow)
        {
            return new LinkExpiredError();
        }

        // don't await creation to avoid slowing down the redirect
        _ = clickWriteRepository.CreateAsync(new Click
        {
            Link = link,
            Referrer = referrer,
            UserAgent = userAgent,
            CreatedAt = utcNow,
        }, ct);
        // TODO: Log exceptions thrown by this task (they currently just fade away)
        
        return link.Url;
    }
}

public record NoMatchingLinkForSlugError() : Error(404);
public record LinkIsDeactivatedError() : Error(410);
public record LinkExpiredError() : Error(410);
