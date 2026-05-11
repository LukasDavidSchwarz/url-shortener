using Api.Shared;

using Domain.Links;

namespace Api.Links;

public static class FollowLinkEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/{slug}", HandleAsync);
    }

    private static async Task<IResult> HandleAsync(
        string slug,
        LinkRedirector linkRedirector,
        HttpContext httpContext,
        CancellationToken ct)
    {
        var referrer = httpContext.Request.Headers.Referer.ToString();
        var userAgent = httpContext.Request.Headers.UserAgent.ToString();
        var result = await linkRedirector.TryRedirect(slug, referrer, userAgent, ct);
        
        return result.IsError 
            ? result.Error.ToErrorResult() 
            : Results.Redirect(result.Value, permanent: false);
    }
}
