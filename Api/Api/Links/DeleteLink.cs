using Api.Shared;

using Domain.Links;

namespace Api.Links;

public static class DeleteLinkEndpoint
{
    public static void Map(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/links/{slug}", HandleAsync);
    }

    private static async Task<IResult> HandleAsync(
        string slug,
        LinkDeactivator linkDeactivator,
        CancellationToken ct)
    {
        var result = await linkDeactivator.DeactivateAsync(slug, ct);
        return result.IsError 
            ? result.Error.ToErrorResult() 
            : Results.NoContent();
    }
}
