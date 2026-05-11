using Domain.Clicks;
using Domain.Shared;

namespace Domain.Links;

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
        if (link.ExpiresAt <= utcNow)
        {
            return new LinkExpiredError();
        }

        // Creation is not awaited intentionally: To avoid slowing down the redirect.
        // CancellationToken.None is used intentionally: the HTTP request token is canceled once the response is sent,
        //   which would abort the in-flight DB write and lose the click.
        _ = clickWriteRepository.CreateAsync(new Click
        {
            Link = link,
            Referrer = referrer,
            UserAgent = userAgent,
            CreatedAt = utcNow,
        }, CancellationToken.None);
        // TODO: Log exceptions thrown by this task (they currently just fade away)
        
        return link.Url;
    }
}

