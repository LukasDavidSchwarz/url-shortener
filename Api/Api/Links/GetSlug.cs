using Api.Shared;
using Domain;
using FastEndpoints;

namespace Api.Links;

public record FollowLinkRequest(string slug);

public class FollowLinkEndpoint(LinkRedirector linkRedirector) : Endpoint<FollowLinkRequest>
{
    public override void Configure()
    {
        Get("/{slug}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(FollowLinkRequest req, CancellationToken ct)
    {
        var referrer = HttpContext.Request.Headers.Referer.ToString();
        var userAgent = HttpContext.Request.Headers.UserAgent.ToString();
        var result = await linkRedirector.TryRedirect(req.slug, referrer, userAgent, ct);
        if (result.IsError)
        {
            await Send.ErrorAsync(result.Error, ct: ct);
            return;
        }
        
        await Send.RedirectAsync(result.Value, isPermanent: false, allowRemoteRedirects: true);
    }
}
