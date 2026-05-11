using Api.Shared;
using Domain;
using FastEndpoints;

namespace Api.Links;

public record DeleteLinkRequest(string slug);

public class DeleteLinkEndpoint(LinkDeactivator linkDeactivator) : Endpoint<DeleteLinkRequest>
{
    public override void Configure()
    {
        Delete("api/links/{slug}");
        AllowAnonymous();
    }

    public override async Task HandleAsync(DeleteLinkRequest req, CancellationToken ct)
    {
        var result = await linkDeactivator.DeactivateAsync(req.slug, ct);
        if (result.IsError)
        {
            await Send.ErrorAsync(result.Error, ct);
            return;
        }

        await Send.NoContentAsync(ct);
    }
}
